using System.ComponentModel.DataAnnotations;

namespace DeskWorkout.Api.DTOs.UserSettings;

public class UpdateUserSettingsRequest
{
    [Range(1, 120)]
    public int TimerIntervalMinutes { get; set; }

    public bool NotificationsEnabled { get; set; }
}
