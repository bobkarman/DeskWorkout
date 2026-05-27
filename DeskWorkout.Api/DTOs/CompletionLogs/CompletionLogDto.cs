namespace DeskWorkout.Api.DTOs.CompletionLogs;

public class CompletionLogDto
{
    public int Id { get; set; }
    public int ExerciseId { get; set; }
    public string ExerciseName { get; set; } = string.Empty;
    public int Reps { get; set; }
    public bool WasSkipped { get; set; }
    public DateTime CompletedAtUtc { get; set; }
}
