using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRManagementSystem.Application.DTOs;
using HRManagementSystem.Domain.Entities;
using HRManagementSystem.Infrastructure.Data;

namespace HRManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CandidatesController : ControllerBase
{
    private readonly HRDbContext _context;

    public CandidatesController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CandidateDto>>> GetCandidates()
    {
        var candidates = await _context.Candidates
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

        return Ok(candidates);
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

        var result = await GetCandidate(candidate.Id);
        return CreatedAtAction(nameof(GetCandidate), new { id = candidate.Id }, result.Value);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCandidate(int id, UpdateCandidateDto dto)
    {
        var candidate = await _context.Candidates.FindAsync(id);
        if (candidate == null)
            return NotFound();

        if (dto.Status.HasValue) candidate.Status = dto.Status.Value;
        if (dto.Notes != null) candidate.Notes = dto.Notes;
        if (dto.InterviewScore.HasValue) candidate.InterviewScore = dto.InterviewScore.Value;
        if (dto.InterviewDate.HasValue) candidate.InterviewDate = dto.InterviewDate.Value;
        
        candidate.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCandidate(int id)
    {
        var candidate = await _context.Candidates.FindAsync(id);
        if (candidate == null)
            return NotFound();

        _context.Candidates.Remove(candidate);
        await _context.SaveChangesAsync();

        return NoContent();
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
