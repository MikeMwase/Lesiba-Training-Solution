using System.ComponentModel.DataAnnotations;
namespace Lesiba.TrainingSolution.Models.Enums;
public enum EquityCode
{
    [Display(Name = "Black African")] BA,
    [Display(Name = "Coloured")] BC,
    [Display(Name = "Indian / Asian")] BI,
    [Display(Name = "White")] WH,
    [Display(Name = "Other")] Oth
}