using Lesiba.TrainingSolution.Data;
using Lesiba.TrainingSolution.Models;
using Lesiba.TrainingSolution.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("LesibaConnection")
    ?? throw new InvalidOperationException("Connection string 'LesibaConnection' is not configured.");

builder.Services.AddDbContext<LesibaDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddIdentity<LesibaUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 10;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<LesibaDbContext>()
.AddDefaultTokenProviders();

// Persist cookie-protection keys so authentication cookies remain valid across
// application restarts. The App_Data folder must be writable by the app pool.
var dataProtectionPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtection-Keys");
Directory.CreateDirectory(dataProtectionPath);

builder.Services.AddDataProtection()
    .SetApplicationName("Lesiba.TrainingSolution")
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionPath));

// Match Thuto's explicit Identity cookie route configuration while retaining
// Lesiba's MVC Account controller endpoints.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.Name = ".Lesiba.Identity";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.SlidingExpiration = true;
});

// MonsterASP terminates HTTPS at its reverse proxy. Honour the original scheme
// before HTTPS redirection and authentication middleware.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

    // Configure KnownProxies/KnownNetworks when MonsterASP supplies its proxy ranges.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();

var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseMiddleware<ProductionErrorLoggingMiddleware>();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        await DbInitializer.InitializeAsync(
            services.GetRequiredService<LesibaDbContext>(),
            services.GetRequiredService<UserManager<LesibaUser>>(),
            services.GetRequiredService<RoleManager<IdentityRole>>(),
            app.Configuration,
            app.Logger,
            app.Environment.IsDevelopment());
    }
    catch (Exception ex) when (!app.Environment.IsDevelopment())
    {
        app.Logger.LogError(ex, "Database initialization failed.");
    }
}

app.Run();

public partial class Program { }
