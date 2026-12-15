using System.ComponentModel.DataAnnotations;
using Lesiba.TrainingSolution.Models.Enums;

namespace Lesiba.TrainingSolution.Models;

public class Learner
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string RegistrationNumber { get; set; } = $"LES-{Guid.NewGuid().ToString()[..8].ToUpperInvariant()}";

    [Required, StringLength(100, MinimumLength = 1), Display(Name = "First Name(s)")]
    public string FirstNames { get; set; } = string.Empty;

    [Required, StringLength(100), Display(Name = "Surname")]
    public string Surname { get; set; } = string.Empty;

    [Required, StringLength(13, MinimumLength = 13), RegularExpression(@"^\d{13}$", ErrorMessage = "Enter a 13-digit South African identity number."), Display(Name = "South African ID Number")]
    public string IdentificationNumber { get; set; } = string.Empty;

    [Required, DataType(DataType.Date), Display(Name = "Date of Birth")]
    public DateTime DateOfBirth { get; set; }

    [Required, StringLength(20), Display(Name = "Gender")]
    public string Gender { get; set; } = string.Empty;

    [Required, Display(Name = "Race / Equity Group")]
    public EquityCode Equity { get; set; }

    [Required, Display(Name = "Citizenship Status")]
    public CitizenStatusCode Citizenship { get; set; }

    [Required, Display(Name = "Disability Status")]
    public DisabilityCode DisabilityStatus { get; set; }

    [Required, Display(Name = "Current Employment Status")]
    public EmploymentStatus CurrentEmployment { get; set; }

    [Required, EmailAddress, StringLength(180), Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required, Phone, StringLength(15), Display(Name = "Mobile Number")]
    public string MobileNumber { get; set; } = string.Empty;

    [Required, StringLength(500), Display(Name = "Residential Address")]
    public string HomeAddress { get; set; } = string.Empty;

    [Required, Display(Name = "Province")]
    public ProvinceCode Province { get; set; }

    [Required, StringLength(10), Display(Name = "Postal Code")]
    public string PostalCode { get; set; } = string.Empty;

    [StringLength(100), Display(Name = "Grant Reference Number")]
    public string? GrantReferenceNumber { get; set; }

    [Display(Name = "Learner Status")]
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Registered;

    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    [Required, Display(Name = "Highest Qualification")]
    public QualificationLevel HighestQualification { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "POPIA data-sharing consent is required.")]
    [Display(Name = "POPIA Data-sharing Consent")]
    public bool HasConsentedToPopiaDataSharing { get; set; }

    public int? WorkplacePlacementId { get; set; }
    public WorkplacePlacement? WorkplacePlacement { get; set; }

    [Display(Name = "Selected Training Programme")]
    public int? CourseId { get; set; }
    public Course? SelectedCourse { get; set; }

    public ICollection<Course> EnrolledCourses { get; set; } = new List<Course>();
    public ICollection<StudentGrantProgramme> GrantProgrammes { get; set; } = new List<StudentGrantProgramme>();
    public ICollection<LearnerDocument> Documents { get; set; } = new List<LearnerDocument>();

    // Retained for compatibility with existing learner records; the form now uses CourseId.
    [StringLength(250)]
    public string? SelectedShortCourse { get; set; }

    [StringLength(180), Display(Name = "Funder Organisation")]
    public string? FunderOrganisation { get; set; }

    [StringLength(500), Display(Name = "Funder Physical Address")]
    public string? FunderPhysicalAddress { get; set; }

    [StringLength(150), Display(Name = "Funder Contact Person")]
    public string? FunderContactPerson { get; set; }

    [StringLength(30), Display(Name = "Funder Contact Number")]
    public string? FunderContactNumber { get; set; }

    [StringLength(100), Display(Name = "Programme Duration")]
    public string? ProgrammeDuration { get; set; }

    [StringLength(100), Display(Name = "Possible Start Date")]
    public string? PossibleStartDate { get; set; }

    public string? CreatedByUserId { get; set; }

    public string FullName => $"{FirstNames} {Surname}";
}