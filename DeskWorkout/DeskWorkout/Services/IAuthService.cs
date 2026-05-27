namespace DeskWorkout.Services;

public interface IAuthService
{
    Task<bool> IsLoggedInAsync();
    Task<bool> LoginAsync(string email, string password);
    Task<bool> RegisterAsync(string email, string password, string displayName);
    Task LogoutAsync();
}
