using System.ComponentModel.DataAnnotations;

namespace Lesiba.TrainingSolution.Models;

public class LearnerDocument
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public Learner Learner { get; set; } = null!;
    [Required, StringLength(100)] public string DocumentType { get; set; } = string.Empty;
    [Required, StringLength(255)] public string OriginalFileName { get; set; } = string.Empty;
    [Required, StringLength(500)] public string StoredFileName { get; set; } = string.Empty;
    [StringLength(100)] public string ContentType { get; set; } = "application/octet-stream";
    public long FileSize { get; set; }
    public bool IsVerified { get; set; }
    [StringLength(1000)] public string? VerificationNotes { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public string? UploadedByUserId { get; set; }
}