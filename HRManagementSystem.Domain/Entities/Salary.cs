namespace HRManagementSystem.Domain.Entities;

public class Salary
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime EffectiveDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Reason { get; set; }
    public decimal? Bonus { get; set; }
    public string? Benefits { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
