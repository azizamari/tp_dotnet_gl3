using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRManagementSystem.Application.DTOs;
using HRManagementSystem.Domain.Entities;
using HRManagementSystem.Infrastructure.Data;

namespace HRManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EquipmentsController : ControllerBase
{
    private readonly HRDbContext _context;

    public EquipmentsController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EquipmentDto>>> GetEquipments()
    {
        var equipments = await _context.Equipments
            .Include(e => e.Employee)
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

        return Ok(equipments);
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

        var result = await GetEquipment(equipment.Id);
        return CreatedAtAction(nameof(GetEquipment), new { id = equipment.Id }, result.Value);
    }

    [HttpPost("{id}/assign")]
    public async Task<IActionResult> AssignEquipment(int id, AssignEquipmentDto dto)
    {
        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment == null)
            return NotFound();

        if (equipment.Status != EquipmentStatus.Available)
            return BadRequest("Equipment is not available for assignment");

        equipment.EmployeeId = dto.EmployeeId;
        equipment.AssignedDate = dto.AssignedDate;
        equipment.Status = EquipmentStatus.Assigned;
        equipment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/return")]
    public async Task<IActionResult> ReturnEquipment(int id)
    {
        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment == null)
            return NotFound();

        equipment.EmployeeId = null;
        equipment.ReturnDate = DateTime.UtcNow;
        equipment.Status = EquipmentStatus.Available;
        equipment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEquipment(int id)
    {
        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment == null)
            return NotFound();

        _context.Equipments.Remove(equipment);
        await _context.SaveChangesAsync();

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
