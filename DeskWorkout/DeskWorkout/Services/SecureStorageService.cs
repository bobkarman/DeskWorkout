namespace DeskWorkout.Services;

public class SecureStorageService : ISecureStorageService
{
    private const string TokenKey = "auth_token";
    private const string UserIdKey = "user_id";

    public Task<string?> GetTokenAsync()
        => SecureStorage.GetAsync(TokenKey);

    public Task SetTokenAsync(string token)
        => SecureStorage.SetAsync(TokenKey, token);

    public Task<string?> GetUserIdAsync()
        => SecureStorage.GetAsync(UserIdKey);

    public Task SetUserIdAsync(string userId)
        => SecureStorage.SetAsync(UserIdKey, userId);

    public Task ClearAllAsync()
    {
        SecureStorage.RemoveAll();
        return Task.CompletedTask;
    }
}
