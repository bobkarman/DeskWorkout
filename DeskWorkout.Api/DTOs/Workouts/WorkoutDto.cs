namespace DeskWorkout.Api.DTOs.Workouts;

public class WorkoutDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public List<WorkoutExerciseDto> Exercises { get; set; } = new();
}
