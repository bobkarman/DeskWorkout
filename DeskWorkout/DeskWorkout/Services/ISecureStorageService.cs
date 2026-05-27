namespace DeskWorkout.Services;

public interface ISecureStorageService
{
    Task<string?> GetTokenAsync();
    Task SetTokenAsync(string token);
    Task<string?> GetUserIdAsync();
    Task SetUserIdAsync(string userId);
    Task ClearAllAsync();
}
