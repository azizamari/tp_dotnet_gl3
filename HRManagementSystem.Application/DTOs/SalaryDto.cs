namespace HRManagementSystem.Application.DTOs;

public class SalaryDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime EffectiveDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Reason { get; set; }
    public decimal? Bonus { get; set; }
    public string? Benefits { get; set; }
}

public class CreateSalaryDto
{
    public int EmployeeId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime EffectiveDate { get; set; }
    public string? Reason { get; set; }
    public decimal? Bonus { get; set; }
    public string? Benefits { get; set; }
}

public class UpdateSalaryDto
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public DateTime EffectiveDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Reason { get; set; }
    public decimal? Bonus { get; set; }
    public string? Benefits { get; set; }
}
