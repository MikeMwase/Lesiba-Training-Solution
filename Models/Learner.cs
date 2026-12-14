using System.ComponentModel.DataAnnotations;
using Lesiba.TrainingSolution.Models.Enums;
namespace Lesiba.TrainingSolution.Models;
public class Learner
{
 public int Id { get; set; }
 [Required, StringLength(30)] public string RegistrationNumber { get; set; } = $"LES-{Guid.NewGuid().ToString()[..8].ToUpperInvariant()}";
 [Required, StringLength(100, MinimumLength=1), Display(Name="First Name(s)")] public string FirstNames { get; set; } = string.Empty;
 [Required, StringLength(100)] public string Surname { get; set; } = string.Empty;
 [Required, StringLength(13, MinimumLength=13), RegularExpression(@"^\d{13}$", ErrorMessage="Enter a 13-digit South African identity number.")] [Display(Name="ID / Passport Number")] public string IdentificationNumber { get; set; } = string.Empty;
 [Required, DataType(DataType.Date)] public DateTime DateOfBirth { get; set; }
 [Required, StringLength(20)] public string Gender { get; set; } = string.Empty;
 [Required] public EquityCode Equity { get; set; }
 [Required] public CitizenStatusCode Citizenship { get; set; }
 [Required] public DisabilityCode DisabilityStatus { get; set; }
 [Required] public EmploymentStatus CurrentEmployment { get; set; }
 [Required, EmailAddress, StringLength(180)] public string Email { get; set; } = string.Empty;
 [Required, Phone, StringLength(15)] public string MobileNumber { get; set; } = string.Empty;
 [Required, StringLength(500)] public string HomeAddress { get; set; } = string.Empty;
 [Required] public ProvinceCode Province { get; set; }
 [Required, StringLength(10)] public string PostalCode { get; set; } = string.Empty;
 [Required] public FundingType PaymentMethod { get; set; }
 [StringLength(150)] public string? GrantProviderName { get; set; }
 [StringLength(100)] public string? GrantReferenceNumber { get; set; }
 public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Registered;
 public DateTime DateCreated { get; set; } = DateTime.UtcNow;
 [Required] public QualificationLevel HighestQualification { get; set; }
 [Required, StringLength(150)] public string FieldOfStudy { get; set; } = string.Empty;
 [Range(typeof(bool),"true","true",ErrorMessage="POPIA data-sharing consent is required.")] public bool HasConsentedToPopiaDataSharing { get; set; }
 public int? WorkplacePlacementId { get; set; } public WorkplacePlacement? WorkplacePlacement { get; set; }
 public ICollection<Course> EnrolledCourses { get; set; } = new List<Course>();
 public ICollection<StudentGrantProgramme> GrantProgrammes { get; set; } = new List<StudentGrantProgramme>();
 public ICollection<LearnerDocument> Documents { get; set; } = new List<LearnerDocument>();
 [StringLength(250)] public string? SelectedShortCourse { get; set; }
 [StringLength(150)] public string? ReferredBy { get; set; }
 [StringLength(100)] public string? HowDidYouHearAboutUs { get; set; }
 [StringLength(180)] public string? FunderOrganisation { get; set; }
 [StringLength(500)] public string? FunderPhysicalAddress { get; set; }
 [StringLength(150)] public string? FunderContactPerson { get; set; }
 [StringLength(30)] public string? FunderContactNumber { get; set; }
 [StringLength(100)] public string? ProgrammeDuration { get; set; }
 [StringLength(100)] public string? PossibleStartDate { get; set; }
 public DateTime DateRegistered { get => DateCreated; set => DateCreated = value; }
 public string? CreatedByUserId { get; set; }
 public string FullName => $"{FirstNames} {Surname}";
}