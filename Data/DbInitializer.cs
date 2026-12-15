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

    private static async Task SeedQctoCoursesAsync(LesibaDbContext context)
    {
        var category = await context.CourseCategories.FirstOrDefaultAsync(x => x.Name == "QCTO");
        if (category is null)
        {
            category = new CourseCategory { Name = "QCTO" };
            context.CourseCategories.Add(category);
            await context.SaveChangesAsync();
        }

        var programmes = new[]
        {
            new { Title = "Livestock Farm Assistant", Code = "SP-250807", Nqf = "2", Credits = 55 },
            new { Title = "Horticultural Farm Worker", Code = "SP-250903", Nqf = "2", Credits = 60 },
            new { Title = "Poultry Production Supervisor", Code = "SP-250904", Nqf = "3", Credits = 44 },
            new { Title = "Landscape and Ornamental Horticulture Supervisor", Code = "SP-250205", Nqf = "3", Credits = 38 }
        };

        foreach (var item in programmes)
        {
            var existing = await context.Courses.FirstOrDefaultAsync(x => x.ProgrammeCode == item.Code);
            if (existing is null)
            {
                context.Courses.Add(new Course
                {
                    Title = item.Title,
                    ProgrammeCode = item.Code,
                    NqfLevel = item.Nqf,
                    Credits = item.Credits,
                    SaqaId = null,
                    Price = 0m,
                    CourseCategoryId = category.Id,
                    ProgramType = "Skills Programme",
                    Status = "Active",
                    Description = "QCTO skills programme. Configure the course fee before invoicing."
                });
            }
            else
            {
                existing.Title = item.Title;
                existing.NqfLevel = item.Nqf;
                existing.Credits = item.Credits;
                existing.CourseCategoryId = category.Id;
                existing.ProgramType = "Skills Programme";
            }
        }

        await context.SaveChangesAsync();

        // Preserve legacy free-text selections and link exact matches to the new course records.
        var courses = await context.Courses.AsNoTracking().ToListAsync();
        var learners = await context.Learners
            .Where(x => x.CourseId == null && x.SelectedShortCourse != null)
            .ToListAsync();

        foreach (var learner in learners)
        {
            var value = learner.SelectedShortCourse!.Trim();
            var match = courses.FirstOrDefault(x =>
                string.Equals(x.Title, value, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.ProgrammeCode, value, StringComparison.OrdinalIgnoreCase));
            if (match is not null)
                learner.CourseId = match.Id;
        }

        if (learners.Count > 0)
            await context.SaveChangesAsync();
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