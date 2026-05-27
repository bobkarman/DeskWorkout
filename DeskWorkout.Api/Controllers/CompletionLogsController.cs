using System.Security.Claims;
using DeskWorkout.Api.Data;
using DeskWorkout.Api.DTOs.CompletionLogs;
using DeskWorkout.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeskWorkout.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CompletionLogsController : ControllerBase
{
    private readonly AppDbContext _db;

    public CompletionLogsController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<CompletionLogDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var userId = GetUserId();

        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 1;
        if (pageSize > 100) pageSize = 100;

        var logs = await _db.CompletionLogs
            .Where(cl => cl.UserId == userId)
            .OrderByDescending(cl => cl.CompletedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(cl => cl.Exercise)
            .Select(cl => new CompletionLogDto
            {
                Id = cl.Id,
                ExerciseId = cl.ExerciseId,
                ExerciseName = cl.Exercise.Name,
                Reps = cl.Reps,
                WasSkipped = cl.WasSkipped,
                CompletedAtUtc = cl.CompletedAtUtc
            })
            .ToListAsync();

        return Ok(logs);
    }

    [HttpPost]
    public async Task<ActionResult<CompletionLogDto>> Create(LogCompletionRequest request)
    {
        var userId = GetUserId();

        var exercise = await _db.Exercises.FindAsync(request.ExerciseId);
        if (exercise == null)
            return BadRequest("Exercise not found.");

        var log = new CompletionLog
        {
            UserId = userId,
            ExerciseId = request.ExerciseId,
            Reps = request.Reps,
            WasSkipped = request.WasSkipped,
            CompletedAtUtc = DateTime.UtcNow
        };

        _db.CompletionLogs.Add(log);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new CompletionLogDto
        {
            Id = log.Id,
            ExerciseId = log.ExerciseId,
            ExerciseName = exercise.Name,
            Reps = log.Reps,
            WasSkipped = log.WasSkipped,
            CompletedAtUtc = log.CompletedAtUtc
        });
    }
}
