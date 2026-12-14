using Microsoft.AspNetCore.Identity;

namespace Lesiba.TrainingSolution.Models;

public class LesibaUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}