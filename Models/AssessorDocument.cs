using System.ComponentModel.DataAnnotations;

namespace Lesiba.TrainingSolution.Models;

public class AssessorDocument
{
    public int Id { get; set; }
    public int AssessorId { get; set; }
    public Assessor Assessor { get; set; } = null!;
    [Required, StringLength(100)] public string DocumentType { get; set; } = string.Empty;
    [Required, StringLength(255)] public string OriginalFileName { get; set; } = string.Empty;
    [Required, StringLength(500)] public string StoredFileName { get; set; } = string.Empty;
    [StringLength(100)] public string ContentType { get; set; } = "application/octet-stream";
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}