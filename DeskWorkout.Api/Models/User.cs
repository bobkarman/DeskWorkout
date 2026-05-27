namespace DeskWorkout.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public UserSettings? Settings { get; set; }
    public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
    public ICollection<CompletionLog> CompletionLogs { get; set; } = new List<CompletionLog>();
    public ICollection<Workout> Workouts { get; set; } = new List<Workout>();
}
