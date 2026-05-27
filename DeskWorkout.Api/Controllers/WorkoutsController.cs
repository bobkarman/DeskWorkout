using System.Security.Claims;
using DeskWorkout.Api.Data;
using DeskWorkout.Api.DTOs.Workouts;
using DeskWorkout.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeskWorkout.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkoutsController : ControllerBase
{
    private readonly AppDbContext _db;

    public WorkoutsController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<WorkoutDto>>> GetAll()
    {
        var userId = GetUserId();
        var workouts = await _db.Workouts
            .Where(w => w.UserId == userId)
            .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.Exercise)
            .OrderByDescending(w => w.CreatedAtUtc)
            .Select(w => new WorkoutDto
            {
                Id = w.Id,
                Name = w.Name,
                CreatedAtUtc = w.CreatedAtUtc,
                Exercises = w.WorkoutExercises
                    .OrderBy(we => we.Order)
                    .Select(we => new WorkoutExerciseDto
                    {
                        ExerciseId = we.ExerciseId,
                        ExerciseName = we.Exercise.Name,
                        Order = we.Order
                    })
                    .ToList()
            })
            .ToListAsync();

        return Ok(workouts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkoutDto>> Get(int id)
    {
        var userId = GetUserId();
        var workout = await _db.Workouts
            .Where(w => w.Id == id && w.UserId == userId)
            .Include(w => w.WorkoutExercises)
                .ThenInclude(we => we.Exercise)
            .FirstOrDefaultAsync();

        if (workout == null)
            return NotFound();

        return Ok(new WorkoutDto
        {
            Id = workout.Id,
            Name = workout.Name,
            CreatedAtUtc = workout.CreatedAtUtc,
            Exercises = workout.WorkoutExercises
                .OrderBy(we => we.Order)
                .Select(we => new WorkoutExerciseDto
                {
                    ExerciseId = we.ExerciseId,
                    ExerciseName = we.Exercise.Name,
                    Order = we.Order
                })
                .ToList()
        });
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutDto>> Create(CreateWorkoutRequest request)
    {
        var userId = GetUserId();

        var exercises = await _db.Exercises
            .Where(e => request.ExerciseIds.Contains(e.Id))
            .Where(e => e.IsPredefined || e.CreatedByUserId == userId)
            .ToListAsync();

        if (exercises.Count != request.ExerciseIds.Count)
            return BadRequest("One or more exercises not found.");

        var workout = new Workout
        {
            Name = request.Name,
            UserId = userId,
            CreatedAtUtc = DateTime.UtcNow
        };

        for (int i = 0; i < request.ExerciseIds.Count; i++)
        {
            workout.WorkoutExercises.Add(new WorkoutExercise
            {
                ExerciseId = request.ExerciseIds[i],
                Order = i
            });
        }

        _db.Workouts.Add(workout);
        await _db.SaveChangesAsync();

        // Reload with exercise names
        await _db.Entry(workout).Collection(w => w.WorkoutExercises).LoadAsync();
        foreach (var we in workout.WorkoutExercises)
            await _db.Entry(we).Reference(x => x.Exercise).LoadAsync();

        return CreatedAtAction(nameof(Get), new { id = workout.Id }, new WorkoutDto
        {
            Id = workout.Id,
            Name = workout.Name,
            CreatedAtUtc = workout.CreatedAtUtc,
            Exercises = workout.WorkoutExercises
                .OrderBy(we => we.Order)
                .Select(we => new WorkoutExerciseDto
                {
                    ExerciseId = we.ExerciseId,
                    ExerciseName = we.Exercise.Name,
                    Order = we.Order
                })
                .ToList()
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateWorkoutRequest request)
    {
        var userId = GetUserId();
        var workout = await _db.Workouts
            .Include(w => w.WorkoutExercises)
            .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

        if (workout == null)
            return NotFound();

        var exercises = await _db.Exercises
            .Where(e => request.ExerciseIds.Contains(e.Id))
            .Where(e => e.IsPredefined || e.CreatedByUserId == userId)
            .ToListAsync();

        if (exercises.Count != request.ExerciseIds.Count)
            return BadRequest("One or more exercises not found.");

        workout.Name = request.Name;

        // Replace exercises
        _db.WorkoutExercises.RemoveRange(workout.WorkoutExercises);
        for (int i = 0; i < request.ExerciseIds.Count; i++)
        {
            workout.WorkoutExercises.Add(new WorkoutExercise
            {
                ExerciseId = request.ExerciseIds[i],
                Order = i
            });
        }

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var workout = await _db.Workouts
            .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

        if (workout == null)
            return NotFound();

        _db.Workouts.Remove(workout);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
