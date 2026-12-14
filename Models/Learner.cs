using System.ComponentModel.DataAnnotations;

namespace Lesiba.TrainingSolution.Models;

public class Learner
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(80)] public string LastName { get; set; } = string.Empty;
    [StringLength(20)] public string? IdentityNumber { get; set; }
    [EmailAddress, StringLength(180)] public string? Email { get; set; }
    [Phone, StringLength(30)] public string? PhoneNumber { get; set; }
    [StringLength(120)] public string? Programme { get; set; }
    [StringLength(40)] public string Status { get; set; } = "Pending";
    public DateTime DateRegistered { get; set; } = DateTime.UtcNow;
    public string? CreatedByUserId { get; set; }
    public ICollection<LearnerDocument> Documents { get; set; } = new List<LearnerDocument>();
    public string FullName => $"{FirstName} {LastName}";
}