using Lesiba.TrainingSolution.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

    // These are initial account credentials. Change them after the first login.
    private static readonly (string Email, string Password, string FullName, string Role)[] StaffAccounts =
    [
        ("admin@lesiba.co.za", "AdminPass123!", "Lesiba Administrator", AdminRole),
        ("staff@lesiba.co.za", "StaffPass123!", "Training Manager", "Training Manager"),
        ("reception@lesiba.co.za", "ReceptionPass123!", "Learner Administrator", "Learner Administrator"),
        ("sarah.jenkins@lesiba.co.za", "AssessorPass123!", "Sarah Jenkins", "Assessor")
    ];

    public static async Task InitializeAsync(
        LesibaDbContext context,
        UserManager<LesibaUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        ILogger logger,
        bool isDevelopment = false)
    {
        // Apply pending schema migrations before creating roles and staff accounts.
        logger.LogInformation("Applying pending database migrations.");
        await context.Database.MigrateAsync();
        logger.LogInformation("Database migrations completed.");

        var failures = new List<string>();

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

        foreach (var account in StaffAccounts)
        {
            await Step($"Account {account.Email}", () => SeedUserAsync(
                userManager,
                account.Email,
                account.FullName,
                account.Role,
                account.Password));
        }

        if (failures.Count > 0)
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

    // Creates an account if missing. Existing passwords are never reset.
    private static async Task SeedUserAsync(
        UserManager<LesibaUser> userManager,
        string email,
        string fullName,
        string role,
        string? password)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new LesibaUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                IsActive = true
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
