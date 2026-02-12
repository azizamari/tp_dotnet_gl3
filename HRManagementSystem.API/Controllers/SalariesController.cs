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
public class SalariesController : ControllerBase
{
    private readonly HRDbContext _context;
    private readonly IHubContext<NotificationHub> _hubContext;

    public SalariesController(HRDbContext context, IHubContext<NotificationHub> hubContext)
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
    public async Task<ActionResult<PaginatedResponse<SalaryDto>>> GetSalaries(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "date",
        [FromQuery] bool sortDesc = true)
    {
        var query = _context.Salaries.Include(s => s.Employee).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();
            query = query.Where(s =>
                (s.Employee != null && (s.Employee.FirstName.ToLower().Contains(search) || s.Employee.LastName.ToLower().Contains(search))) ||
                (s.Reason != null && s.Reason.ToLower().Contains(search)));
        }

        query = sortBy?.ToLower() switch
        {
            "amount" => sortDesc ? query.OrderByDescending(s => s.Amount) : query.OrderBy(s => s.Amount),
            "employee" => sortDesc ? query.OrderByDescending(s => s.Employee!.FirstName) : query.OrderBy(s => s.Employee!.FirstName),
            _ => sortDesc ? query.OrderByDescending(s => s.EffectiveDate) : query.OrderBy(s => s.EffectiveDate)
        };

        var totalCount = await query.CountAsync();
        var salaries = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new SalaryDto
            {
                Id = s.Id,
                EmployeeId = s.EmployeeId,
                EmployeeName = s.Employee != null ? $"{s.Employee.FirstName} {s.Employee.LastName}" : null,
                Amount = s.Amount,
                Currency = s.Currency,
                EffectiveDate = s.EffectiveDate,
                EndDate = s.EndDate,
                Reason = s.Reason,
                Bonus = s.Bonus,
                Benefits = s.Benefits
            })
            .ToListAsync();

        return Ok(new PaginatedResponse<SalaryDto>
        {
            Items = salaries,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpGet("employee/{employeeId}")]
    public async Task<ActionResult<IEnumerable<SalaryDto>>> GetEmployeeSalaries(int employeeId)
    {
        var salaries = await _context.Salaries
            .Include(s => s.Employee)
            .Where(s => s.EmployeeId == employeeId)
            .Select(s => new SalaryDto
            {
                Id = s.Id,
                EmployeeId = s.EmployeeId,
                EmployeeName = s.Employee != null ? $"{s.Employee.FirstName} {s.Employee.LastName}" : null,
                Amount = s.Amount,
                Currency = s.Currency,
                EffectiveDate = s.EffectiveDate,
                EndDate = s.EndDate,
                Reason = s.Reason,
                Bonus = s.Bonus,
                Benefits = s.Benefits
            })
            .OrderByDescending(s => s.EffectiveDate)
            .ToListAsync();

        return Ok(salaries);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SalaryDto>> CreateSalary(CreateSalaryDto dto)
    {
        var previousSalary = await _context.Salaries
            .Where(s => s.EmployeeId == dto.EmployeeId && s.EndDate == null)
            .FirstOrDefaultAsync();

        if (previousSalary != null)
            previousSalary.EndDate = dto.EffectiveDate.AddDays(-1);

        var salary = new Salary
        {
            EmployeeId = dto.EmployeeId,
            Amount = dto.Amount,
            Currency = dto.Currency,
            EffectiveDate = dto.EffectiveDate,
            Reason = dto.Reason,
            Bonus = dto.Bonus,
            Benefits = dto.Benefits,
            CreatedAt = DateTime.UtcNow
        };

        _context.Salaries.Add(salary);
        await _context.SaveChangesAsync();

        var employee = await _context.Employees.FindAsync(dto.EmployeeId);
        await LogAudit("Salary", salary.Id, "Created",
            $"New salary of {dto.Currency} {dto.Amount:N0} for {employee?.FirstName} {employee?.LastName}");
        await _hubContext.Clients.All.SendAsync(NotificationMessages.Notification, new
        {
            type = "info",
            title = "Salary Updated",
            message = $"{employee?.FirstName} {employee?.LastName}'s salary set to {dto.Currency} {dto.Amount:N0}"
        });

        var result = await _context.Salaries
            .Include(s => s.Employee)
            .Where(s => s.Id == salary.Id)
            .Select(s => new SalaryDto
            {
                Id = s.Id,
                EmployeeId = s.EmployeeId,
                EmployeeName = s.Employee != null ? $"{s.Employee.FirstName} {s.Employee.LastName}" : null,
                Amount = s.Amount,
                Currency = s.Currency,
                EffectiveDate = s.EffectiveDate,
                EndDate = s.EndDate,
                Reason = s.Reason,
                Bonus = s.Bonus,
                Benefits = s.Benefits
            })
            .FirstOrDefaultAsync();

        return CreatedAtAction(nameof(GetEmployeeSalaries), new { employeeId = salary.EmployeeId }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateSalary(int id, UpdateSalaryDto dto)
    {
        var salary = await _context.Salaries.Include(s => s.Employee).FirstOrDefaultAsync(s => s.Id == id);
        if (salary == null)
            return NotFound();

        salary.Amount = dto.Amount;
        salary.Currency = dto.Currency;
        salary.EffectiveDate = dto.EffectiveDate;
        salary.EndDate = dto.EndDate;
        salary.Reason = dto.Reason;
        salary.Bonus = dto.Bonus;
        salary.Benefits = dto.Benefits;

        await _context.SaveChangesAsync();

        await LogAudit("Salary", salary.Id, "Updated",
            $"Salary updated to {dto.Currency} {dto.Amount:N0} for {salary.Employee?.FirstName} {salary.Employee?.LastName}");
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteSalary(int id)
    {
        var salary = await _context.Salaries.FindAsync(id);
        if (salary == null)
            return NotFound();

        _context.Salaries.Remove(salary);
        await _context.SaveChangesAsync();

        await LogAudit("Salary", id, "Deleted", $"Salary record #{id} deleted");
        return NoContent();
    }
}
