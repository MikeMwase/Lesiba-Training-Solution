using System.ComponentModel.DataAnnotations;

namespace Lesiba.TrainingSolution.Models;

public class Course
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string Code { get; set; } = string.Empty;
    [Required, StringLength(180)] public string Name { get; set; } = string.Empty;
    [StringLength(80)] public string Category { get; set; } = string.Empty;
    [Required, StringLength(60)] public string ProgrammeType { get; set; } = "Short Course";
    [StringLength(120)] public string? QualificationReference { get; set; }
    [StringLength(1000)] public string? Description { get; set; }
    [StringLength(40)] public string Status { get; set; } = "Draft";
    public ICollection<CourseModule> Modules { get; set; } = new List<CourseModule>();
}