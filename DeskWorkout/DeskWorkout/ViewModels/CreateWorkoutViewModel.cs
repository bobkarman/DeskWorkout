using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeskWorkout.Models;
using DeskWorkout.Services;

namespace DeskWorkout.ViewModels;

public partial class CreateWorkoutViewModel : ObservableObject
{
    private readonly IApiService _apiService;

    public CreateWorkoutViewModel(IApiService apiService)
    {
        _apiService = apiService;
    }

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public ObservableCollection<SelectableExercise> Exercises { get; } = new();

    [RelayCommand]
    private async Task LoadExercisesAsync()
    {
        IsBusy = true;
        Exercises.Clear();
        var exercises = await _apiService.GetExercisesAsync();
        foreach (var exercise in exercises)
        {
            Exercises.Add(new SelectableExercise
            {
                Id = exercise.Id,
                Name = exercise.Name
            });
        }
        IsBusy = false;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            StatusMessage = "Name is required.";
            return;
        }

        var selectedIds = Exercises
            .Where(e => e.IsSelected)
            .Select(e => e.Id)
            .ToList();

        if (selectedIds.Count == 0)
        {
            StatusMessage = "Select at least one exercise.";
            return;
        }

        IsBusy = true;
        StatusMessage = string.Empty;

        var workout = await _apiService.CreateWorkoutAsync(Name.Trim(), selectedIds);

        if (workout != null)
        {
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            StatusMessage = "Failed to save workout.";
        }

        IsBusy = false;
    }
}
