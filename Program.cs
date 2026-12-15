using Lesiba.TrainingSolution.Data;
using Lesiba.TrainingSolution.Models;
using Lesiba.TrainingSolution.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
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
.AddDefaultTokenProviders()
.AddDefaultUI();

// Persist cookie-protection keys so authentication cookies remain valid across
// application restarts. The App_Data folder must be writable by the app pool.
var dataProtectionPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "DataProtection-Keys");
Directory.CreateDirectory(dataProtectionPath);

// Make sure the writable folders exist on a fresh deployment.
var appDataPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(Path.Combine(appDataPath, "uploads"));
Directory.CreateDirectory(Path.Combine(appDataPath, "logs"));

builder.Services.AddDataProtection()
    .SetApplicationName("Lesiba.TrainingSolution")
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionPath));

// Route all authentication endpoints through ASP.NET Core Identity Razor Pages.
// SameAsRequest allows the auth cookie to work on HTTP deployments as well as HTTPS.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.Cookie.Name = ".Lesiba.Identity";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.SlidingExpiration = true;
});

// Honour the original scheme supplied by MonsterASP's reverse proxy.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

    // Configure KnownProxies/KnownNetworks when MonsterASP supplies its proxy ranges.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

var app = builder.Build();

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    // HSTS is intentionally not enabled: this deployment must remain reachable over HTTP.
}

app.UseMiddleware<ProductionErrorLoggingMiddleware>();

// HTTPS redirection is intentionally disabled so HTTP requests are not redirected.
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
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

        // Record a successful first-run check in a file so it can be confirmed on hosts
        // where stdout logging is switched off (for example MonsterASP).
        var userManager = services.GetRequiredService<UserManager<LesibaUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userCount = await userManager.Users.CountAsync();
        var roleCount = await roleManager.Roles.CountAsync();
        app.Logger.LogInformation("Startup complete. Users: {Users}, Roles: {Roles}.", userCount, roleCount);
        WriteStartupLog(appDataPath, $"Startup OK. Users: {userCount}, Roles: {roleCount}.");
    }
    catch (Exception ex) when (!app.Environment.IsDevelopment())
    {
        app.Logger.LogError(ex, "Database initialization failed.");
        WriteStartupLog(appDataPath, "Database initialization FAILED." + Environment.NewLine + ex);
    }
}

app.Run();

static void WriteStartupLog(string appDataPath, string message)
{
    try
    {
        var file = Path.Combine(appDataPath, "logs", $"startup-{DateTime.UtcNow:yyyyMMdd}.log");
        File.AppendAllText(file, $"[{DateTime.UtcNow:O}] {message}{Environment.NewLine}");
    }
    catch
    {
        // Logging must never stop the application from starting.
    }
}

public partial class Program { }