namespace DeskWorkout.Api.Models;

public class CompletionLog
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ExerciseId { get; set; }
    public int Reps { get; set; }
    public bool WasSkipped { get; set; }
    public DateTime CompletedAtUtc { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
}
