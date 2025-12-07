namespace HRManagementSystem.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }
    public DateTime HireDate { get; set; }
    public EmploymentStatus Status { get; set; }
    public string? ProfilePicture { get; set; }
    public string? EmergencyContact { get; set; }
    public string? EmergencyPhone { get; set; }
    
    // Navigation properties
    public ICollection<Salary> Salaries { get; set; } = new List<Salary>();
    public ICollection<Equipment> Equipments { get; set; } = new List<Equipment>();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public enum EmploymentStatus
{
    Active,
    OnLeave,
    Terminated,
    Retired
}
