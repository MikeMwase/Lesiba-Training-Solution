using Microsoft.AspNetCore.Identity;

namespace Lesiba.TrainingSolution.Data;

public static class RoleSeeder
{
    public static readonly string[] Roles =
    [
        "System Administrator",
        "Training Manager",
        "Learner Administrator",
        "Assessor",
        "Compliance Officer",
        "Reporting Officer"
    ];

    public static async Task SeedAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in Roles)
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
    }
}