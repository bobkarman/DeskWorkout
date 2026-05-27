using System.ComponentModel.DataAnnotations;

namespace DeskWorkout.Api.DTOs.Exercises;

public class CreateExerciseRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(1, 1000)]
    public int DefaultReps { get; set; }
}
