namespace HRManagementSystem.Domain.Entities;

public class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public int? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DateTime? AssignedDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public EquipmentStatus Status { get; set; }
    public string? Notes { get; set; }
    public decimal? PurchasePrice { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public enum EquipmentStatus
{
    Available,
    Assigned,
    UnderMaintenance,
    Retired
}
