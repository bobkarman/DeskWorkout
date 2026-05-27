using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeskWorkout.Services;

namespace DeskWorkout.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private readonly IAuthService _authService;

    public SettingsViewModel(IApiService apiService, IAuthService authService)
    {
        _apiService = apiService;
        _authService = authService;
    }

    [ObservableProperty]
    private int _timerIntervalMinutes = 20;

    [ObservableProperty]
    private bool _notificationsEnabled = true;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [RelayCommand]
    private async Task LoadSettingsAsync()
    {
        IsBusy = true;
        var settings = await _apiService.GetUserSettingsAsync();
        if (settings != null)
        {
            TimerIntervalMinutes = settings.TimerIntervalMinutes;
            NotificationsEnabled = settings.NotificationsEnabled;
        }
        IsBusy = false;
    }

    [RelayCommand]
    private async Task SaveSettingsAsync()
    {
        IsBusy = true;
        StatusMessage = string.Empty;

        var success = await _apiService.UpdateUserSettingsAsync(TimerIntervalMinutes, NotificationsEnabled);
        StatusMessage = success ? "Settings saved." : "Failed to save settings.";

        IsBusy = false;
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        await _authService.LogoutAsync();
    }
}
