using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeskWorkout.Models;
using DeskWorkout.Services;

namespace DeskWorkout.ViewModels;

public partial class WorkoutsViewModel : ObservableObject
{
    private readonly IApiService _apiService;

    public WorkoutsViewModel(IApiService apiService)
    {
        _apiService = apiService;
    }

    public ObservableCollection<Workout> Workouts { get; } = new();

    [ObservableProperty]
    private bool _isRefreshing;

    [RelayCommand]
    private async Task LoadWorkoutsAsync()
    {
        Workouts.Clear();
        var workouts = await _apiService.GetWorkoutsAsync();
        foreach (var workout in workouts)
            Workouts.Add(workout);
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        await LoadWorkoutsAsync();
        IsRefreshing = false;
    }

    [RelayCommand]
    private async Task AddWorkoutAsync()
    {
        await Shell.Current.GoToAsync("createworkout");
    }

    [RelayCommand]
    private async Task DeleteWorkoutAsync(Workout workout)
    {
        var success = await _apiService.DeleteWorkoutAsync(workout.Id);
        if (success)
            Workouts.Remove(workout);
    }
}
