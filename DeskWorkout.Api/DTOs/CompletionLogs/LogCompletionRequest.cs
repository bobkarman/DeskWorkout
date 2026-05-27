using System.ComponentModel.DataAnnotations;

namespace DeskWorkout.Api.DTOs.CompletionLogs;

public class LogCompletionRequest
{
    [Required]
    public int ExerciseId { get; set; }

    [Range(0, 1000)]
    public int Reps { get; set; }

    public bool WasSkipped { get; set; }
}
