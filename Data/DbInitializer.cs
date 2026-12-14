using Lesiba.TrainingSolution.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Lesiba.TrainingSolution.Data;

public static class DbInitializer
{
    private const string AdminRole = "System Administrator";

    private static readonly string[] Roles =
    [
        AdminRole,
        "Training Manager",
        "Learner Administrator",
        "Assessor",
        "Compliance Officer",
        "Reporting Officer"
    ];

    public static async Task InitializeAsync(
        LesibaDbContext context,
        UserManager<LesibaUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        ILogger logger,
        bool isDevelopment = false)
    {
        var failures = new List<string>();

        // Each step runs on its own, so one failure doesn't stop the rest.
        async Task Step(string name, Func<Task> action)
        {
            try
            {
                await action();
                logger.LogInformation("Seed step OK: {Step}", name);
            }
            catch (Exception ex)
            {
                context.ChangeTracker.Clear();
                failures.Add(name);
                logger.LogError(ex, "Seed step FAILED: {Step}", name);
            }
        }

        await Step("Roles", () => SeedRolesAsync(roleManager));

        // First administrator, from user secrets or hosting settings
        await Step("Administrator", () => SeedUserAsync(
            userManager, configuration.GetSection("SeedAdmin"), AdminRole));

        // Optional extra staff: SeedUsers:0:Email, SeedUsers:0:Password, SeedUsers:0:Role ...
        foreach (var section in configuration.GetSection("SeedUsers").GetChildren())
        {
            await Step($"Staff user {section.Key}", () => SeedUserAsync(
                userManager, section, section["Role"]));
        }

        if (failures.Count > 0 && isDevelopment)
        {
            throw new InvalidOperationException(
                "Seeding failed for: " + string.Join(", ", failures) + ". See the log for details.");
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole(role)), $"Create role {role}");
        }
    }

    // Creates the account if missing. Existing passwords are never reset.
    private static async Task SeedUserAsync(
        UserManager<LesibaUser> userManager, IConfigurationSection settings, string? role)
    {
        var email = settings["Email"];
        var password = settings["Password"];

        if (string.IsNullOrWhiteSpace(email))
            return;

        if (role is null || !Roles.Contains(role))
            throw new InvalidOperationException($"Unknown or missing role for {email}.");

        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            // No password configured: nothing to create
            if (string.IsNullOrWhiteSpace(password))
                return;

            user = new LesibaUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = settings["FullName"] ?? role
            };
            EnsureSucceeded(await userManager.CreateAsync(user, password), $"Create user {email}");
        }

        if (!await userManager.IsInRoleAsync(user, role))
            EnsureSucceeded(await userManager.AddToRoleAsync(user, role), $"Add {email} to {role}");
    }

    private static void EnsureSucceeded(IdentityResult result, string action)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"{action} failed: " + string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}