using System.ComponentModel.DataAnnotations;
namespace Lesiba.TrainingSolution.Models.Enums;
public enum QualificationLevel
{
    [Display(Name = "Below Grade 12 (NQF Levels 1–3)")] BelowMatric,
    [Display(Name = "National Senior Certificate / Matric / N3 (NQF Level 4)")] Matric,
    [Display(Name = "Higher Certificate / N4 (NQF Level 5)")] HigherCertificate,
    [Display(Name = "National Diploma / Advanced Certificate / N6 (NQF Level 6)")] Diploma,
    [Display(Name = "Bachelor's Degree / Advanced Diploma (NQF Level 7)")] Bachelors,
    [Display(Name = "Honours Degree / Postgraduate Diploma (NQF Level 8)")] Honours,
    [Display(Name = "Master's Degree (NQF Level 9)")] Masters,
    [Display(Name = "Doctoral Degree / PhD (NQF Level 10)")] Doctorate
}