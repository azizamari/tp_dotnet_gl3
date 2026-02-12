using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using HRManagementSystem.Application.DTOs;
using HRManagementSystem.Domain.Entities;
using HRManagementSystem.Infrastructure.Data;
using HRManagementSystem.API.Hubs;
using System.Security.Claims;

namespace HRManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CandidatesController : ControllerBase
{
    private readonly HRDbContext _context;
    private readonly IHubContext<NotificationHub> _hubContext;

    public CandidatesController(HRDbContext context, IHubContext<NotificationHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    private string? GetCurrentUser() => User.FindFirstValue(ClaimTypes.Name);

    private async Task LogAudit(string entityType, int entityId, string action, string? description = null)
    {
        var log = new AuditLog
        {
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            Description = description,
            PerformedBy = GetCurrentUser(),
            Timestamp = DateTime.UtcNow
        };
        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync();
        await _hubContext.Clients.All.SendAsync(NotificationMessages.AuditLogCreated, new AuditLogDto
        {
            Id = log.Id,
            EntityType = log.EntityType,
            EntityId = log.EntityId,
            Action = log.Action,
            Description = log.Description,
            PerformedBy = log.PerformedBy,
            Timestamp = log.Timestamp
        });
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedResponse<CandidateDto>>> GetCandidates(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] CandidateStatus? status = null,
        [FromQuery] string? sortBy = "date",
        [FromQuery] bool sortDesc = true)
    {
        var query = _context.Candidates.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();
            query = query.Where(c =>
                c.FirstName.ToLower().Contains(search) ||
                c.LastName.ToLower().Contains(search) ||
                c.Email.ToLower().Contains(search) ||
                c.Position.ToLower().Contains(search));
        }

        if (status.HasValue)
            query = query.Where(c => c.Status == status.Value);

        query = sortBy?.ToLower() switch
        {
            "name" => sortDesc ? query.OrderByDescending(c => c.FirstName) : query.OrderBy(c => c.FirstName),
            "position" => sortDesc ? query.OrderByDescending(c => c.Position) : query.OrderBy(c => c.Position),
            "status" => sortDesc ? query.OrderByDescending(c => c.Status) : query.OrderBy(c => c.Status),
            _ => sortDesc ? query.OrderByDescending(c => c.ApplicationDate) : query.OrderBy(c => c.ApplicationDate)
        };

        var totalCount = await query.CountAsync();
        var candidates = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CandidateDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phone = c.Phone,
                Position = c.Position,
                Resume = c.Resume,
                Status = c.Status,
                ApplicationDate = c.ApplicationDate,
                Notes = c.Notes,
                InterviewScore = c.InterviewScore,
                InterviewDate = c.InterviewDate
            })
            .ToListAsync();

        return Ok(new PaginatedResponse<CandidateDto>
        {
            Items = candidates,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CandidateDto>> GetCandidate(int id)
    {
        var candidate = await _context.Candidates
            .Where(c => c.Id == id)
            .Select(c => new CandidateDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phone = c.Phone,
                Position = c.Position,
                Resume = c.Resume,
                Status = c.Status,
                ApplicationDate = c.ApplicationDate,
                Notes = c.Notes,
                InterviewScore = c.InterviewScore,
                InterviewDate = c.InterviewDate
            })
            .FirstOrDefaultAsync();

        if (candidate == null)
            return NotFound();

        return Ok(candidate);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CandidateDto>> CreateCandidate(CreateCandidateDto dto)
    {
        var candidate = new Candidate
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Position = dto.Position,
            Resume = dto.Resume,
            Status = CandidateStatus.Applied,
            Notes = dto.Notes,
            ApplicationDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        _context.Candidates.Add(candidate);
        await _context.SaveChangesAsync();

        await LogAudit("Candidate", candidate.Id, "Created", $"Candidate {candidate.FirstName} {candidate.LastName} applied for {candidate.Position}");
        await _hubContext.Clients.All.SendAsync(NotificationMessages.Notification, new
        {
            type = "success",
            title = "New Candidate",
            message = $"{candidate.FirstName} {candidate.LastName} applied for {candidate.Position}"
        });

        var result = await GetCandidate(candidate.Id);
        return CreatedAtAction(nameof(GetCandidate), new { id = candidate.Id }, result.Value);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCandidate(int id, UpdateCandidateDto dto)
    {
        var candidate = await _context.Candidates.FindAsync(id);
        if (candidate == null)
            return NotFound();

        var oldStatus = candidate.Status;
        candidate.FirstName = dto.FirstName;
        candidate.LastName = dto.LastName;
        candidate.Email = dto.Email;
        candidate.Phone = dto.Phone;
        candidate.Position = dto.Position;
        candidate.Resume = dto.Resume;
        candidate.Status = dto.Status;
        candidate.Notes = dto.Notes;
        candidate.InterviewScore = dto.InterviewScore;
        candidate.InterviewDate = dto.InterviewDate;
        candidate.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var statusChanged = dto.Status != oldStatus;
        await LogAudit("Candidate", candidate.Id, "Updated",
            statusChanged ? $"Candidate {candidate.FirstName} {candidate.LastName} status changed to {candidate.Status}" :
            $"Candidate {candidate.FirstName} {candidate.LastName} updated");

        if (statusChanged)
        {
            await _hubContext.Clients.All.SendAsync(NotificationMessages.Notification, new
            {
                type = candidate.Status == CandidateStatus.Hired ? "success" : "info",
                title = "Candidate Status Update",
                message = $"{candidate.FirstName} {candidate.LastName} → {candidate.Status}"
            });
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteCandidate(int id)
    {
        var candidate = await _context.Candidates.FindAsync(id);
        if (candidate == null)
            return NotFound();

        var name = $"{candidate.FirstName} {candidate.LastName}";
        _context.Candidates.Remove(candidate);
        await _context.SaveChangesAsync();

        await LogAudit("Candidate", id, "Deleted", $"Candidate {name} removed");
        return NoContent();
    }

    [HttpPost("{id}/convert")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeDto>> ConvertToEmployee(int id, ConvertCandidateDto dto)
    {
        var candidate = await _context.Candidates.FindAsync(id);
        if (candidate == null)
            return NotFound(new { message = "Candidate not found" });

        if (candidate.Status != CandidateStatus.Hired)
            return BadRequest(new { message = "Only candidates with 'Hired' status can be converted to employees" });

        // Check if employee with same email already exists
        var existingEmployee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == candidate.Email);
        if (existingEmployee != null)
            return BadRequest(new { message = "An employee with this email already exists" });

        // Check department exists
        var department = await _context.Departments.FindAsync(dto.DepartmentId);
        if (department == null)
            return BadRequest(new { message = "Department not found" });

        var employee = new Employee
        {
            FirstName = candidate.FirstName,
            LastName = candidate.LastName,
            Email = candidate.Email,
            Phone = candidate.Phone,
            Position = candidate.Position,
            DepartmentId = dto.DepartmentId,
            HireDate = dto.HireDate,
            Status = EmploymentStatus.Active,
            DateOfBirth = DateTime.UtcNow.AddYears(-25), // Default, should be updated
            Address = "To be updated",
            CreatedAt = DateTime.UtcNow
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        // Create initial salary
        if (dto.InitialSalary > 0)
        {
            var salary = new Salary
            {
                EmployeeId = employee.Id,
                Amount = dto.InitialSalary,
                Currency = dto.Currency,
                EffectiveDate = dto.HireDate,
                Reason = "Initial salary - converted from candidate",
                CreatedAt = DateTime.UtcNow
            };
            _context.Salaries.Add(salary);
            await _context.SaveChangesAsync();
        }

        await LogAudit("Candidate", candidate.Id, "Converted",
            $"Candidate {candidate.FirstName} {candidate.LastName} converted to Employee #{employee.Id} in {department.Name}");

        await _hubContext.Clients.All.SendAsync(NotificationMessages.Notification, new
        {
            type = "success",
            title = "Candidate Converted!",
            message = $"{candidate.FirstName} {candidate.LastName} is now an employee in {department.Name}"
        });

        return Ok(new EmployeeDto
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            Phone = employee.Phone,
            Position = employee.Position,
            DepartmentId = employee.DepartmentId,
            DepartmentName = department.Name,
            HireDate = employee.HireDate,
            Status = employee.Status,
            DateOfBirth = employee.DateOfBirth,
            Address = employee.Address
        });
    }

    [HttpGet("stats")]
    public async Task<ActionResult<object>> GetStats()
    {
        var total = await _context.Candidates.CountAsync();
        var applied = await _context.Candidates.CountAsync(c => c.Status == CandidateStatus.Applied);
        var interview = await _context.Candidates.CountAsync(c => c.Status == CandidateStatus.Interview);
        var hired = await _context.Candidates.CountAsync(c => c.Status == CandidateStatus.Hired);

        return Ok(new { total, applied, interview, hired });
    }
}
