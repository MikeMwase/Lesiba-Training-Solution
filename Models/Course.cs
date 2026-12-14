using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lesiba.TrainingSolution.Models;

public class Course
{
    public int Id { get; set; }

    [Required, StringLength(180)]
    public string Title { get; set; } = string.Empty;

    [Required, Display(Name = "SAQA ID")]
    public int SaqaId { get; set; }

    [StringLength(30), Display(Name = "NQF Level")]
    public string NqfLevel { get; set; } = string.Empty;

    [Required, Column(TypeName = "decimal(18,2)"), Display(Name = "Course Fee")]
    public decimal Price { get; set; }

    [Required, Display(Name = "Course Category")]
    public int CourseCategoryId { get; set; }

    [Required, StringLength(30), Display(Name = "Programme Type")]
    public string ProgramType { get; set; } = "Other";

    // This navigation property is populated by EF Core, not by the create form.
    // Keeping it nullable prevents MVC from treating it as a required form field.
    [ForeignKey(nameof(CourseCategoryId))]
    public CourseCategory? Category { get; set; }

    public ICollection<Assessor> Assessors { get; set; } = new List<Assessor>();
    public ICollection<CourseModule> Modules { get; set; } = new List<CourseModule>();
    public ICollection<Learner> StudentEnrollments { get; set; } = new List<Learner>();

    public string? Description { get; set; }

    [StringLength(40)]
    public string Status { get; set; } = "Draft";
}
