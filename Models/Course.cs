using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lesiba.TrainingSolution.Models;

public class Course
{
    public int Id { get; set; }

    [Required, StringLength(180), Display(Name = "Programme Name")]
    public string Title { get; set; } = string.Empty;

    [StringLength(30), Display(Name = "SAQA ID (if assigned)")]
    public int? SaqaId { get; set; }

    [Required, StringLength(30), Display(Name = "Programme Code")]
    public string ProgrammeCode { get; set; } = string.Empty;

    [StringLength(30), Display(Name = "NQF Level")]
    public string NqfLevel { get; set; } = string.Empty;

    [Range(0, 10000), Display(Name = "Credits")]
    public int Credits { get; set; }

    [Required, Column(TypeName = "decimal(18,2)"), Display(Name = "Course Fee (R)")]
    public decimal Price { get; set; }

    [Required, Display(Name = "Programme Category")]
    public int CourseCategoryId { get; set; }

    [Required, StringLength(30), Display(Name = "Programme Type")]
    public string ProgramType { get; set; } = "Other";

    [ForeignKey(nameof(CourseCategoryId))]
    public CourseCategory? Category { get; set; }

    public ICollection<Assessor> Assessors { get; set; } = new List<Assessor>();
    public ICollection<CourseModule> Modules { get; set; } = new List<CourseModule>();
    public ICollection<Learner> StudentEnrollments { get; set; } = new List<Learner>();

    public string? Description { get; set; }

    [StringLength(40), Display(Name = "Programme Status")]
    public string Status { get; set; } = "Draft";
}