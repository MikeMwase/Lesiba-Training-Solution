using System.ComponentModel.DataAnnotations;
namespace Lesiba.TrainingSolution.Models;
public class CourseModule
{
 public int Id { get; set; }
 [Required, StringLength(180)] public string ModuleName { get; set; } = string.Empty;
 [StringLength(50)] public string ModuleCode { get; set; } = string.Empty;
 [Required] public int CourseId { get; set; }
 public Course Course { get; set; } = null!;
}