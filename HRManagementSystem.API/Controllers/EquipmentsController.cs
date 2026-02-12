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
public class EquipmentsController : ControllerBase
{
    private readonly HRDbContext _context;
    private readonly IHubContext<NotificationHub> _hubContext;

    public EquipmentsController(HRDbContext context, IHubContext<NotificationHub> hubContext)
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
    public async Task<ActionResult<PaginatedResponse<EquipmentDto>>> GetEquipments(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] EquipmentStatus? status = null,
        [FromQuery] string? sortBy = "name",
        [FromQuery] bool sortDesc = false)
    {
        var query = _context.Equipments.Include(e => e.Employee).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.ToLower();
            query = query.Where(e =>
                e.Name.ToLower().Contains(search) ||
                e.Type.ToLower().Contains(search) ||
                (e.SerialNumber != null && e.SerialNumber.ToLower().Contains(search)));
        }

        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        query = sortBy?.ToLower() switch
        {
            "type" => sortDesc ? query.OrderByDescending(e => e.Type) : query.OrderBy(e => e.Type),
            "status" => sortDesc ? query.OrderByDescending(e => e.Status) : query.OrderBy(e => e.Status),
            _ => sortDesc ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name)
        };

        var totalCount = await query.CountAsync();
        var equipments = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EquipmentDto
            {
                Id = e.Id,
                Name = e.Name,
                Type = e.Type,
                SerialNumber = e.SerialNumber,
                EmployeeId = e.EmployeeId,
                EmployeeName = e.Employee != null ? $"{e.Employee.FirstName} {e.Employee.LastName}" : null,
                AssignedDate = e.AssignedDate,
                ReturnDate = e.ReturnDate,
                Status = e.Status,
                Notes = e.Notes,
                PurchasePrice = e.PurchasePrice,
                PurchaseDate = e.PurchaseDate
            })
            .ToListAsync();

        return Ok(new PaginatedResponse<EquipmentDto>
        {
            Items = equipments,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EquipmentDto>> GetEquipment(int id)
    {
        var equipment = await _context.Equipments
            .Include(e => e.Employee)
            .Where(e => e.Id == id)
            .Select(e => new EquipmentDto
            {
                Id = e.Id,
                Name = e.Name,
                Type = e.Type,
                SerialNumber = e.SerialNumber,
                EmployeeId = e.EmployeeId,
                EmployeeName = e.Employee != null ? $"{e.Employee.FirstName} {e.Employee.LastName}" : null,
                AssignedDate = e.AssignedDate,
                ReturnDate = e.ReturnDate,
                Status = e.Status,
                Notes = e.Notes,
                PurchasePrice = e.PurchasePrice,
                PurchaseDate = e.PurchaseDate
            })
            .FirstOrDefaultAsync();

        if (equipment == null)
            return NotFound();

        return Ok(equipment);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EquipmentDto>> CreateEquipment(CreateEquipmentDto dto)
    {
        var equipment = new Equipment
        {
            Name = dto.Name,
            Type = dto.Type,
            SerialNumber = dto.SerialNumber,
            Status = EquipmentStatus.Available,
            Notes = dto.Notes,
            PurchasePrice = dto.PurchasePrice,
            PurchaseDate = dto.PurchaseDate,
            CreatedAt = DateTime.UtcNow
        };

        _context.Equipments.Add(equipment);
        await _context.SaveChangesAsync();

        await LogAudit("Equipment", equipment.Id, "Created", $"Equipment '{equipment.Name}' added");
        var result = await GetEquipment(equipment.Id);
        return CreatedAtAction(nameof(GetEquipment), new { id = equipment.Id }, result.Value);
    }

    [HttpPost("{id}/assign")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignEquipment(int id, AssignEquipmentDto dto)
    {
        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment == null)
            return NotFound();

        if (equipment.Status != EquipmentStatus.Available)
            return BadRequest("Equipment is not available for assignment");

        var employee = await _context.Employees.FindAsync(dto.EmployeeId);
        if (employee == null)
            return BadRequest("Employee not found");

        equipment.EmployeeId = dto.EmployeeId;
        equipment.AssignedDate = dto.AssignedDate;
        equipment.Status = EquipmentStatus.Assigned;
        equipment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await LogAudit("Equipment", equipment.Id, "Assigned",
            $"Equipment '{equipment.Name}' assigned to {employee.FirstName} {employee.LastName}");
        await _hubContext.Clients.All.SendAsync(NotificationMessages.Notification, new
        {
            type = "info",
            title = "Equipment Assigned",
            message = $"'{equipment.Name}' assigned to {employee.FirstName} {employee.LastName}"
        });

        return NoContent();
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateEquipment(int id, UpdateEquipmentDto dto)
    {
        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment == null)
            return NotFound();

        equipment.Name = dto.Name;
        equipment.Type = dto.Type;
        equipment.SerialNumber = dto.SerialNumber;
        equipment.Status = dto.Status;
        equipment.Notes = dto.Notes;
        equipment.PurchasePrice = dto.PurchasePrice;
        equipment.PurchaseDate = dto.PurchaseDate;
        equipment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await LogAudit("Equipment", equipment.Id, "Updated", $"Equipment '{equipment.Name}' updated");
        return NoContent();
    }

    [HttpPost("{id}/return")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReturnEquipment(int id)
    {
        var equipment = await _context.Equipments.Include(e => e.Employee).FirstOrDefaultAsync(e => e.Id == id);
        if (equipment == null)
            return NotFound();

        var empName = equipment.Employee != null ? $"{equipment.Employee.FirstName} {equipment.Employee.LastName}" : "Unknown";

        equipment.EmployeeId = null;
        equipment.ReturnDate = DateTime.UtcNow;
        equipment.Status = EquipmentStatus.Available;
        equipment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        await LogAudit("Equipment", equipment.Id, "Returned", $"Equipment '{equipment.Name}' returned by {empName}");
        await _hubContext.Clients.All.SendAsync(NotificationMessages.Notification, new
        {
            type = "info",
            title = "Equipment Returned",
            message = $"'{equipment.Name}' has been returned by {empName}"
        });

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteEquipment(int id)
    {
        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment == null)
            return NotFound();

        var name = equipment.Name;
        _context.Equipments.Remove(equipment);
        await _context.SaveChangesAsync();

        await LogAudit("Equipment", id, "Deleted", $"Equipment '{name}' deleted");
        return NoContent();
    }

    [HttpGet("stats")]
    public async Task<ActionResult<object>> GetStats()
    {
        var total = await _context.Equipments.CountAsync();
        var available = await _context.Equipments.CountAsync(e => e.Status == EquipmentStatus.Available);
        var assigned = await _context.Equipments.CountAsync(e => e.Status == EquipmentStatus.Assigned);

        return Ok(new { total, available, assigned });
    }
}
