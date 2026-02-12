namespace HRManagementSystem.Application.DTOs;

public class AuditLogDto
{
    public int Id { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Changes { get; set; }
    public string? PerformedBy { get; set; }
    public DateTime Timestamp { get; set; }
    public string? Description { get; set; }
}
