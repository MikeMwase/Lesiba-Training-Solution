using System.ComponentModel.DataAnnotations;

namespace Lesiba.TrainingSolution.Models;

public class CourseModule
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    [Required, StringLength(180)] public string Name { get; set; } = string.Empty;
    [StringLength(1000)] public string? LearningOutcomes { get; set; }
    public int Sequence { get; set; }
}