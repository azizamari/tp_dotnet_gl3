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
public class DepartmentsController : ControllerBase
{
    private readonly HRDbContext _context;
    private readonly IHubContext<NotificationHub> _hubContext;

    public DepartmentsController(HRDbContext context, IHubContext<NotificationHub> hubContext)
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
    public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartments()
    {
        var departments = await _context.Departments
            .Include(d => d.Manager)
            .Include(d => d.Employees)
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                ManagerId = d.ManagerId,
                ManagerName = d.Manager != null ? $"{d.Manager.FirstName} {d.Manager.LastName}" : null,
                EmployeeCount = d.Employees.Count
            })
            .ToListAsync();

        return Ok(departments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DepartmentDto>> GetDepartment(int id)
    {
        var department = await _context.Departments
            .Include(d => d.Manager)
            .Include(d => d.Employees)
            .Where(d => d.Id == id)
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                ManagerId = d.ManagerId,
                ManagerName = d.Manager != null ? $"{d.Manager.FirstName} {d.Manager.LastName}" : null,
                EmployeeCount = d.Employees.Count
            })
            .FirstOrDefaultAsync();

        if (department == null)
            return NotFound();

        return Ok(department);
    }

    [HttpGet("orgchart")]
    public async Task<ActionResult<List<OrgChartNodeDto>>> GetOrgChart()
    {
        var departments = await _context.Departments
            .Include(d => d.Manager)
            .Include(d => d.Employees)
            .ToListAsync();

        var orgChart = new List<OrgChartNodeDto>();

        foreach (var dept in departments)
        {
            var deptNode = new OrgChartNodeDto
            {
                Id = dept.Id,
                Name = dept.Name,
                Position = dept.Description,
                Type = "department",
                Children = new List<OrgChartNodeDto>()
            };

            if (dept.Manager != null)
            {
                var managerNode = new OrgChartNodeDto
                {
                    Id = dept.Manager.Id,
                    Name = $"{dept.Manager.FirstName} {dept.Manager.LastName}",
                    Position = dept.Manager.Position,
                    Department = dept.Name,
                    ProfilePicture = dept.Manager.ProfilePicture,
                    Type = "manager"
                };
                deptNode.Children.Add(managerNode);
            }

            foreach (var emp in dept.Employees.Where(e => e.Id != dept.ManagerId))
            {
                deptNode.Children.Add(new OrgChartNodeDto
                {
                    Id = emp.Id,
                    Name = $"{emp.FirstName} {emp.LastName}",
                    Position = emp.Position,
                    Department = dept.Name,
                    ProfilePicture = emp.ProfilePicture,
                    Type = "employee"
                });
            }

            orgChart.Add(deptNode);
        }

        return Ok(orgChart);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DepartmentDto>> CreateDepartment(CreateDepartmentDto dto)
    {
        var department = new Department
        {
            Name = dto.Name,
            Description = dto.Description,
            ManagerId = dto.ManagerId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        await LogAudit("Department", department.Id, "Created", $"Department '{department.Name}' created");
        await _hubContext.Clients.All.SendAsync(NotificationMessages.Notification, new
        {
            type = "success",
            title = "New Department",
            message = $"Department '{department.Name}' has been created"
        });

        var result = await GetDepartment(department.Id);
        return CreatedAtAction(nameof(GetDepartment), new { id = department.Id }, result.Value);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateDepartment(int id, CreateDepartmentDto dto)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null)
            return NotFound();

        department.Name = dto.Name;
        department.Description = dto.Description;
        department.ManagerId = dto.ManagerId;
        department.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await LogAudit("Department", department.Id, "Updated", $"Department '{department.Name}' updated");
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null)
            return NotFound();

        var hasEmployees = await _context.Employees.AnyAsync(e => e.DepartmentId == id);
        if (hasEmployees)
            return BadRequest("Cannot delete department with employees");

        var name = department.Name;
        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        await LogAudit("Department", id, "Deleted", $"Department '{name}' deleted");
        return NoContent();
    }
}
