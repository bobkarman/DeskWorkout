using System.Security.Claims;
using DeskWorkout.Api.Data;
using DeskWorkout.Api.DTOs.UserSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeskWorkout.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserSettingsController : ControllerBase
{
    private readonly AppDbContext _db;

    public UserSettingsController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<UserSettingsDto>> Get()
    {
        var userId = GetUserId();
        var settings = await _db.UserSettings.FirstOrDefaultAsync(s => s.UserId == userId);

        if (settings == null)
            return NotFound();

        return Ok(new UserSettingsDto
        {
            TimerIntervalMinutes = settings.TimerIntervalMinutes,
            NotificationsEnabled = settings.NotificationsEnabled
        });
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateUserSettingsRequest request)
    {
        var userId = GetUserId();
        var settings = await _db.UserSettings.FirstOrDefaultAsync(s => s.UserId == userId);

        if (settings == null)
            return NotFound();

        settings.TimerIntervalMinutes = request.TimerIntervalMinutes;
        settings.NotificationsEnabled = request.NotificationsEnabled;
        settings.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }
}
