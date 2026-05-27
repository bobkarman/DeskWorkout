using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeskWorkout.Services;

namespace DeskWorkout.ViewModels;

public partial class AddExerciseViewModel : ObservableObject
{
    private readonly IApiService _apiService;

    public AddExerciseViewModel(IApiService apiService)
    {
        _apiService = apiService;
    }

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private string _category = string.Empty;

    [ObservableProperty]
    private int _defaultReps = 10;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            StatusMessage = "Name is required.";
            return;
        }

        IsBusy = true;
        StatusMessage = string.Empty;

        var exercise = await _apiService.CreateExerciseAsync(Name.Trim(), Description.Trim(), Category.Trim(), DefaultReps);

        if (exercise != null)
        {
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            StatusMessage = "Failed to save exercise.";
        }

        IsBusy = false;
    }
}
