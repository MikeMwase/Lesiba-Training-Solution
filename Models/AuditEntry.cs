using System.ComponentModel.DataAnnotations;

namespace Lesiba.TrainingSolution.Models;

public class AuditEntry
{
    public int Id { get; set; }
    [Required, StringLength(256)] public string UserId { get; set; } = string.Empty;
    [Required, StringLength(100)] public string Action { get; set; } = string.Empty;
    [Required, StringLength(100)] public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    [StringLength(2000)] public string? Details { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}