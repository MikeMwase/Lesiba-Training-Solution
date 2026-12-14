using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Lesiba.TrainingSolution.Models;
public class Assessor
{
 public int Id { get; set; }
 [StringLength(450)] public string? UserId { get; set; }
 [Required, StringLength(100), Display(Name="First Name")] public string FirstName { get; set; } = string.Empty;
 [Required, StringLength(100), Display(Name="Last Name")] public string LastName { get; set; } = string.Empty;
 [Required, StringLength(50), Display(Name="SETA/QCTO Assessor Reg No.")] public string RegistrationNumber { get; set; } = string.Empty;
 [Phone, StringLength(30), Display(Name="Contact Number")] public string ContactNumber { get; set; } = string.Empty;
 [EmailAddress, StringLength(180), Display(Name="Email Address")] public string EmailAddress { get; set; } = string.Empty;
 public ICollection<Course> Courses { get; set; } = new List<Course>();
 public ICollection<AssessorDocument> Documents { get; set; } = new List<AssessorDocument>();
 [NotMapped] public string FullName => $"{FirstName} {LastName}";
}