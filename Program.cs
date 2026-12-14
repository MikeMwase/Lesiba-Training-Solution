using Lesiba.TrainingSolution.Data;
using Lesiba.TrainingSolution.Models;
using Lesiba.TrainingSolution.Services;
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

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// This must run inside the exception handler so it can log exceptions before they are rendered safely.
app.UseMiddleware<ProductionErrorLoggingMiddleware>();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

// Migrations are applied manually; this only seeds roles and staff accounts.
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
        app.Logger.LogError(ex, "Database seeding failed.");
    }
}

app.Run();

public partial class Program { }