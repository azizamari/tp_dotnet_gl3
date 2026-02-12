namespace HRManagementSystem.Application.DTOs;

public class ConvertCandidateDto
{
    public int CandidateId { get; set; }
    public int DepartmentId { get; set; }
    public DateTime HireDate { get; set; } = DateTime.UtcNow;
    public decimal InitialSalary { get; set; }
    public string Currency { get; set; } = "USD";
}
