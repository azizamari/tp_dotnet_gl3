namespace HRManagementSystem.Domain.Entities;

public class Candidate
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Resume { get; set; }
    public CandidateStatus Status { get; set; }
    public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
    public int? InterviewScore { get; set; }
    public DateTime? InterviewDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public enum CandidateStatus
{
    Applied,
    Screening,
    Interview,
    Offered,
    Hired,
    Rejected
}
