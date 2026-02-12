using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Application.DTOs;

public class CandidateDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Resume { get; set; }
    public CandidateStatus Status { get; set; }
    public DateTime ApplicationDate { get; set; }
    public string? Notes { get; set; }
    public int? InterviewScore { get; set; }
    public DateTime? InterviewDate { get; set; }
}

public class CreateCandidateDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Resume { get; set; }
    public string? Notes { get; set; }
}

public class UpdateCandidateDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Resume { get; set; }
    public CandidateStatus Status { get; set; }
    public string? Notes { get; set; }
    public int? InterviewScore { get; set; }
    public DateTime? InterviewDate { get; set; }
}
