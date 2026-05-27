using System.Security.Claims;
using DeskWorkout.Api.Data;
using DeskWorkout.Api.DTOs.Exercises;
using DeskWorkout.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeskWorkout.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExercisesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ExercisesController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<ExerciseDto>>> GetAll()
    {
        var userId = GetUserId();
        var exercises = await _db.Exercises
            .Where(e => e.IsPredefined || e.CreatedByUserId == userId)
            .Select(e => new ExerciseDto
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                Category = e.Category,
                DefaultReps = e.DefaultReps,
                IsPredefined = e.IsPredefined
            })
            .ToListAsync();

        return Ok(exercises);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExerciseDto>> GetById(int id)
    {
        var userId = GetUserId();
        var exercise = await _db.Exercises
            .Where(e => e.Id == id && (e.IsPredefined || e.CreatedByUserId == userId))
            .Select(e => new ExerciseDto
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                Category = e.Category,
                DefaultReps = e.DefaultReps,
                IsPredefined = e.IsPredefined
            })
            .FirstOrDefaultAsync();

        if (exercise == null)
            return NotFound();

        return Ok(exercise);
    }

    [HttpGet("random")]
    public async Task<ActionResult<ExerciseDto>> GetRandom()
    {
        var userId = GetUserId();
        var exercises = await _db.Exercises
            .Where(e => e.IsPredefined || e.CreatedByUserId == userId)
            .ToListAsync();

        if (exercises.Count == 0)
            return NotFound("No exercises available.");

        var random = exercises[Random.Shared.Next(exercises.Count)];

        return Ok(new ExerciseDto
        {
            Id = random.Id,
            Name = random.Name,
            Description = random.Description,
            Category = random.Category,
            DefaultReps = random.DefaultReps,
            IsPredefined = random.IsPredefined
        });
    }

    [HttpPost]
    public async Task<ActionResult<ExerciseDto>> Create(CreateExerciseRequest request)
    {
        var userId = GetUserId();
        var exercise = new Exercise
        {
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            DefaultReps = request.DefaultReps,
            IsPredefined = false,
            CreatedByUserId = userId,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Exercises.Add(exercise);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new ExerciseDto
        {
            Id = exercise.Id,
            Name = exercise.Name,
            Description = exercise.Description,
            Category = exercise.Category,
            DefaultReps = exercise.DefaultReps,
            IsPredefined = exercise.IsPredefined
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateExerciseRequest request)
    {
        var userId = GetUserId();
        var exercise = await _db.Exercises.FindAsync(id);

        if (exercise == null)
            return NotFound();

        if (exercise.IsPredefined || exercise.CreatedByUserId != userId)
            return Forbid();

        exercise.Name = request.Name;
        exercise.Description = request.Description;
        exercise.Category = request.Category;
        exercise.DefaultReps = request.DefaultReps;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var exercise = await _db.Exercises.FindAsync(id);

        if (exercise == null)
            return NotFound();

        if (exercise.IsPredefined || exercise.CreatedByUserId != userId)
            return Forbid();

        _db.Exercises.Remove(exercise);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
