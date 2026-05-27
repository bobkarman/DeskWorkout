namespace DeskWorkout.Api.Models;

public class UserSettings
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TimerIntervalMinutes { get; set; } = 20;
    public bool NotificationsEnabled { get; set; } = true;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}
