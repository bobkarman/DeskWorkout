namespace DeskWorkout.Api.DTOs.Workouts;

public class WorkoutExerciseDto
{
    public int ExerciseId { get; set; }
    public string ExerciseName { get; set; } = string.Empty;
    public int Order { get; set; }
}
