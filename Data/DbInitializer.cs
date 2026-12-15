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

    // Initial account credentials. Change them after the first login.
    // A configuration setting (e.g. Seed__AdminPassword) overrides the default if present.
    private static readonly (string Email, string PasswordKey, string DefaultPassword, string FullName, string Role)[] StaffAccounts =
    [
        ("admin@lesiba.co.za", "Seed:AdminPassword", "AdminPass123!", "Lesiba Administrator", AdminRole),
        ("staff@lesiba.co.za", "Seed:StaffPassword", "StaffPass123!", "Training Manager", "Training Manager"),
        ("reception@lesiba.co.za", "Seed:ReceptionPassword", "ReceptionPass123!", "Learner Administrator", "Learner Administrator"),
        ("sarah.jenkins@lesiba.co.za", "Seed:AssessorPassword", "AssessorPass123!", "Sarah Jenkins", "Assessor")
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
        await Step("QCTO course catalogue", () => SeedQctoCoursesAsync(context));

        var resetPasswords = string.Equals(
            configuration["Seed:ResetPasswords"], "true", StringComparison.OrdinalIgnoreCase);

        foreach (var account in StaffAccounts)
        {
            var configured = configuration[account.PasswordKey];
            var password = string.IsNullOrWhiteSpace(configured) ? account.DefaultPassword : configured;

            await Step($"Account {account.Email}", () => SeedUserAsync(
                userManager,
                account.Email,
                account.FullName,
                account.Role,
                password,
                resetPasswords));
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

    // Creates an account if missing. Existing passwords are only changed when
    // Seed:ResetPasswords is "true" (use it once, then remove the setting).
    private static async Task SeedUserAsync(
        UserManager<LesibaUser> userManager,
        string email,
        string fullName,
        string role,
        string password,
        bool resetPassword)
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
        else if (resetPassword)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            EnsureSucceeded(await userManager.ResetPasswordAsync(user, token, password), $"Reset password {email}");

            user.IsActive = true;
            user.LockoutEnd = null;
            EnsureSucceeded(await userManager.UpdateAsync(user), $"Reactivate {email}");
            await userManager.ResetAccessFailedCountAsync(user);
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