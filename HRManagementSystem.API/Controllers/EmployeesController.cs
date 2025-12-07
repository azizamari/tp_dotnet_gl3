using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRManagementSystem.Application.DTOs;
using HRManagementSystem.Domain.Entities;
using HRManagementSystem.Infrastructure.Data;

namespace HRManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly HRDbContext _context;

    public EmployeesController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
    {
        var employees = await _context.Employees
            .Include(e => e.Department)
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

        return Ok(employees);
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
    public async Task<ActionResult<EmployeeDto>> CreateEmployee(CreateEmployeeDto dto)
    {
        // Check if email already exists
        var existingEmployee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Email == dto.Email);
        
        if (existingEmployee != null)
        {
            return BadRequest(new { message = "An employee with this email address already exists." });
        }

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
        
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE constraint failed") == true)
        {
            return BadRequest(new { message = "An employee with this email address already exists." });
        }

        var result = await GetEmployee(employee.Id);
        return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, result.Value);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(int id, UpdateEmployeeDto dto)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
            return NotFound();

        // Check if email is being changed and if it already exists
        if (dto.Email != null && dto.Email != employee.Email)
        {
            var existingEmployee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == dto.Email);
            
            if (existingEmployee != null)
            {
                return BadRequest(new { message = "An employee with this email address already exists." });
            }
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

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE constraint failed") == true)
        {
            return BadRequest(new { message = "An employee with this email address already exists." });
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
            return NotFound();

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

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
