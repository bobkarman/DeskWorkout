using System.ComponentModel.DataAnnotations;

namespace DeskWorkout.Api.DTOs.Workouts;

public class UpdateWorkoutRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public List<int> ExerciseIds { get; set; } = new();
}
