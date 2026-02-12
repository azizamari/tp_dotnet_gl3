using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRManagementSystem.Application.DTOs;
using HRManagementSystem.Domain.Entities;
using HRManagementSystem.Infrastructure.Data;

namespace HRManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly HRDbContext _context;

    public AdminController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet("users")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
    {
        var users = await _context.Users
            .Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Role = u.Role,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPut("users/{id}/role")]
    public async Task<IActionResult> UpdateUserRole(int id, UpdateUserRoleDto dto)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return NotFound();

        // Prevent changing the last admin to a regular user
        if (user.Role == UserRole.Admin && dto.Role == UserRole.User)
        {
            var adminCount = await _context.Users.CountAsync(u => u.Role == UserRole.Admin);
            if (adminCount <= 1)
                return BadRequest("Cannot change the role of the last admin user");
        }

        user.Role = dto.Role;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
            return NotFound();

        // Prevent deleting the last admin
        if (user.Role == UserRole.Admin)
        {
            var adminCount = await _context.Users.CountAsync(u => u.Role == UserRole.Admin);
            if (adminCount <= 1)
                return BadRequest("Cannot delete the last admin user");
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<object>> GetAdminDashboard()
    {
        var totalEmployees = await _context.Employees.CountAsync();
        var totalCandidates = await _context.Candidates.CountAsync();
        var totalEquipment = await _context.Equipments.CountAsync();
        var totalUsers = await _context.Users.CountAsync();
        var recentLogs = await _context.AuditLogs
            .OrderByDescending(a => a.Timestamp)
            .Take(10)
            .Select(a => new AuditLogDto
            {
                Id = a.Id,
                EntityType = a.EntityType,
                EntityId = a.EntityId,
                Action = a.Action,
                Description = a.Description,
                PerformedBy = a.PerformedBy,
                Timestamp = a.Timestamp
            })
            .ToListAsync();

        return Ok(new
        {
            totalEmployees,
            totalCandidates,
            totalEquipment,
            totalUsers,
            recentLogs
        });
    }
}
