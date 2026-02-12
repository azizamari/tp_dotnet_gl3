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
public class EmployeesController : ControllerBase
{
    private readonly HRDbContext _context;
    private readonly IHubContext<NotificationHub> _hubContext;

    public EmployeesController(HRDbContext context, IHubContext<NotificationHub> hubContext)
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
    public async Task<ActionResult<PaginatedResponse<EmployeeDto>>> GetEmployees(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] int? departmentId = null,
        [FromQuery] EmploymentStatus? status = null,
        [FromQuery] string? sortBy = "name",
        [FromQuery] bool sortDesc = false)
    {
        var query = _context.Employees.Include(e => e.Department).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();
            query = query.Where(e =>
                e.FirstName.ToLower().Contains(search) ||
                e.LastName.ToLower().Contains(search) ||
                e.Email.ToLower().Contains(search) ||
                e.Position.ToLower().Contains(search));
        }

        if (departmentId.HasValue)
            query = query.Where(e => e.DepartmentId == departmentId.Value);
        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        query = sortBy?.ToLower() switch
        {
            "email" => sortDesc ? query.OrderByDescending(e => e.Email) : query.OrderBy(e => e.Email),
            "position" => sortDesc ? query.OrderByDescending(e => e.Position) : query.OrderBy(e => e.Position),
            "department" => sortDesc ? query.OrderByDescending(e => e.Department!.Name) : query.OrderBy(e => e.Department!.Name),
            "hiredate" => sortDesc ? query.OrderByDescending(e => e.HireDate) : query.OrderBy(e => e.HireDate),
            "status" => sortDesc ? query.OrderByDescending(e => e.Status) : query.OrderBy(e => e.Status),
            _ => sortDesc ? query.OrderByDescending(e => e.FirstName).ThenByDescending(e => e.LastName) : query.OrderBy(e => e.FirstName).ThenBy(e => e.LastName)
        };

        var totalCount = await query.CountAsync();
        var employees = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                DateOfBirth = e.DateOfBirth,
                Address = e.Address,
                Position = e.Position,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : null,
                HireDate = e.HireDate,
                Status = e.Status,
                ProfilePicture = e.ProfilePicture,
                EmergencyContact = e.EmergencyContact,
                EmergencyPhone = e.EmergencyPhone
            })
            .ToListAsync();

        return Ok(new PaginatedResponse<EmployeeDto>
        {
            Items = employees,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
    {
        var employee = await _context.Employees
            .Include(e => e.Department)
            .Where(e => e.Id == id)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                DateOfBirth = e.DateOfBirth,
                Address = e.Address,
                Position = e.Position,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : null,
                HireDate = e.HireDate,
                Status = e.Status,
                ProfilePicture = e.ProfilePicture,
                EmergencyContact = e.EmergencyContact,
                EmergencyPhone = e.EmergencyPhone
            })
            .FirstOrDefaultAsync();

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeDto>> CreateEmployee(CreateEmployeeDto dto)
    {
        var existingEmployee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Email == dto.Email);

        if (existingEmployee != null)
            return BadRequest(new { message = "An employee with this email address already exists." });

        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            DateOfBirth = dto.DateOfBirth,
            Address = dto.Address,
            Position = dto.Position,
            DepartmentId = dto.DepartmentId,
            HireDate = dto.HireDate,
            Status = EmploymentStatus.Active,
            EmergencyContact = dto.EmergencyContact,
            EmergencyPhone = dto.EmergencyPhone,
            CreatedAt = DateTime.UtcNow
        };

        _context.Employees.Add(employee);

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE constraint failed") == true)
        {
            return BadRequest(new { message = "An employee with this email address already exists." });
        }

        await LogAudit("Employee", employee.Id, "Created", $"Employee {employee.FirstName} {employee.LastName} created");
        await _hubContext.Clients.All.SendAsync(NotificationMessages.Notification, new
        {
            type = "success",
            title = "New Employee",
            message = $"{employee.FirstName} {employee.LastName} has been added as {employee.Position}"
        });

        var result = await GetEmployee(employee.Id);
        return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, result.Value);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
            return NotFound();

        if (dto.Email != null && dto.Email != employee.Email)
        {
            var existingEmployee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == dto.Email);
            if (existingEmployee != null)
                return BadRequest(new { message = "An employee with this email address already exists." });
        }

        if (dto.FirstName != null) employee.FirstName = dto.FirstName;
        if (dto.LastName != null) employee.LastName = dto.LastName;
        if (dto.Email != null) employee.Email = dto.Email;
        if (dto.Phone != null) employee.Phone = dto.Phone;
        if (dto.DateOfBirth.HasValue) employee.DateOfBirth = dto.DateOfBirth.Value;
        if (dto.Address != null) employee.Address = dto.Address;
        if (dto.Position != null) employee.Position = dto.Position;
        if (dto.DepartmentId.HasValue) employee.DepartmentId = dto.DepartmentId.Value;
        if (dto.Status.HasValue) employee.Status = dto.Status.Value;
        if (dto.EmergencyContact != null) employee.EmergencyContact = dto.EmergencyContact;
        if (dto.EmergencyPhone != null) employee.EmergencyPhone = dto.EmergencyPhone;
        employee.UpdatedAt = DateTime.UtcNow;

        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE constraint failed") == true)
        {
            return BadRequest(new { message = "An employee with this email address already exists." });
        }

        await LogAudit("Employee", employee.Id, "Updated", $"Employee {employee.FirstName} {employee.LastName} updated");
        await _hubContext.Clients.All.SendAsync(NotificationMessages.Notification, new
        {
            type = "info",
            title = "Employee Updated",
            message = $"{employee.FirstName} {employee.LastName}'s profile has been updated"
        });

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
            return NotFound();

        var name = $"{employee.FirstName} {employee.LastName}";
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        await LogAudit("Employee", id, "Deleted", $"Employee {name} deleted");
        await _hubContext.Clients.All.SendAsync(NotificationMessages.Notification, new
        {
            type = "warning",
            title = "Employee Removed",
            message = $"{name} has been removed from the system"
        });

        return NoContent();
    }

    [HttpGet("stats")]
    public async Task<ActionResult<object>> GetStats()
    {
        var total = await _context.Employees.CountAsync();
        var active = await _context.Employees.CountAsync(e => e.Status == EmploymentStatus.Active);
        var onLeave = await _context.Employees.CountAsync(e => e.Status == EmploymentStatus.OnLeave);

        return Ok(new { total, active, onLeave });
    }
}
