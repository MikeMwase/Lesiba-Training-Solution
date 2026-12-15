using System.ComponentModel.DataAnnotations;
namespace Lesiba.TrainingSolution.Models.Enums;
public enum CitizenStatusCode
{
    [Display(Name = "SA Citizen")] SACitizen = 3,
    [Display(Name = "Permanent Resident")] PermanentResident = 1,
    [Display(Name = "Refugee")] Refugee = 2,
    [Display(Name = "Dual Citizen")] Dual = 4,
    [Display(Name = "Unknown / Not specified")] Unknown = 0
}