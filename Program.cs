using Lesiba.TrainingSolution.Data;
using Lesiba.TrainingSolution.Models;
using Lesiba.TrainingSolution.Services;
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

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.SlidingExpiration = true;
});

// MonsterASP terminates HTTPS at its reverse proxy. Honour the original scheme
// so HTTPS redirection and secure authentication cookies use the browser scheme.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

    // The hosting proxy address is not fixed in this deployment.
    // Restrict this to the hosting proxy IP if MonsterASP publishes one.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();

var app = builder.Build();

// Must run before HTTPS redirection, authentication, and other middleware.
app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Logs unexpected errors without exposing exception details to public visitors.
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
        // Keep the public website running if the database is unavailable.
        app.Logger.LogError(ex, "Database initialization failed.");
    }
}

app.Run();

public partial class Program { }
