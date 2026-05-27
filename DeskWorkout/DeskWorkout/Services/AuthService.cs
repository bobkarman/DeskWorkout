namespace DeskWorkout.Services;

public class AuthService : IAuthService
{
    private readonly IApiService _apiService;
    private readonly ISecureStorageService _secureStorage;

    public AuthService(IApiService apiService, ISecureStorageService secureStorage)
    {
        _apiService = apiService;
        _secureStorage = secureStorage;
    }

    public async Task<bool> IsLoggedInAsync()
    {
        var token = await _secureStorage.GetTokenAsync();
        return !string.IsNullOrEmpty(token);
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        var response = await _apiService.LoginAsync(email, password);
        if (response == null) return false;

        await _secureStorage.SetTokenAsync(response.Token);
        await _secureStorage.SetUserIdAsync(response.UserId.ToString());
        return true;
    }

    public async Task<bool> RegisterAsync(string email, string password, string displayName)
    {
        var response = await _apiService.RegisterAsync(email, password, displayName);
        if (response == null) return false;

        await _secureStorage.SetTokenAsync(response.Token);
        await _secureStorage.SetUserIdAsync(response.UserId.ToString());
        return true;
    }

    public async Task LogoutAsync()
    {
        await _secureStorage.ClearAllAsync();
        await Shell.Current.GoToAsync("//login");
    }
}
