using System.ComponentModel.DataAnnotations;
namespace Lesiba.TrainingSolution.Models.Enums;
public enum EmploymentStatus
{
    [Display(Name = "Employed")] Employed = 1,
    [Display(Name = "Unemployed and looking for work")] Unemployed = 2,
    [Display(Name = "Not working – Student / Scholar")] Student = 6,
    [Display(Name = "Not working – Person with a disability")] Disabled = 8
}