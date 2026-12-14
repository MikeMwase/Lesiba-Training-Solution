using System.ComponentModel.DataAnnotations;

namespace Lesiba.TrainingSolution.Models;

public class Assessor
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string FirstName { get; set; } = string.Empty;
    [Required, StringLength(80)] public string LastName { get; set; } = string.Empty;
    [Required, StringLength(100)] public string RegistrationNumber { get; set; } = string.Empty;
    [StringLength(180)] public string? AccreditationBody { get; set; }
    [StringLength(500)] public string? ScopeOfPractice { get; set; }
    [StringLength(40)] public string Status { get; set; } = "Pending Verification";
    public DateTime? RegistrationExpiryDate { get; set; }
    public ICollection<AssessorDocument> Documents { get; set; } = new List<AssessorDocument>();
    public string FullName => $"{FirstName} {LastName}";
}