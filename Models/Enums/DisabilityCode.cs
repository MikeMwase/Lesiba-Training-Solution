using System.ComponentModel.DataAnnotations;
namespace Lesiba.TrainingSolution.Models.Enums;
public enum DisabilityCode
{
    [Display(Name = "No Disability")] None,
    [Display(Name = "Sight Difficulty")] Sight = 1,
    [Display(Name = "Hearing Difficulty")] Hearing = 2,
    [Display(Name = "Communication Difficulty")] Communication = 3,
    [Display(Name = "Physical Disability")] Physical = 4,
    [Display(Name = "Intellectual Disability")] Intellectual = 5,
    [Display(Name = "Emotional / Mental Health Difficulty")] Emotional = 6,
    [Display(Name = "Multiple Disabilities")] Multiple = 7
}