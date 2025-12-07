using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRManagementSystem.Application.DTOs;
using HRManagementSystem.Domain.Entities;
using HRManagementSystem.Infrastructure.Data;

namespace HRManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalariesController : ControllerBase
{
    private readonly HRDbContext _context;

    public SalariesController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SalaryDto>>> GetSalaries()
    {
        var salaries = await _context.Salaries
            .Include(s => s.Employee)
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

        return Ok(salaries);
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
    public async Task<ActionResult<SalaryDto>> CreateSalary(CreateSalaryDto dto)
    {
        // End previous salary if exists
        var previousSalary = await _context.Salaries
            .Where(s => s.EmployeeId == dto.EmployeeId && s.EndDate == null)
            .FirstOrDefaultAsync();

        if (previousSalary != null)
        {
            previousSalary.EndDate = dto.EffectiveDate.AddDays(-1);
        }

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

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSalary(int id)
    {
        var salary = await _context.Salaries.FindAsync(id);
        if (salary == null)
            return NotFound();

        _context.Salaries.Remove(salary);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
