namespace DeskWorkout.Models;

public class WorkoutExercise
{
    public int ExerciseId { get; set; }
    public string ExerciseName { get; set; } = string.Empty;
    public int Order { get; set; }
}
