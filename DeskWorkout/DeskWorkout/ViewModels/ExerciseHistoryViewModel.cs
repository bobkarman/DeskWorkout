using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeskWorkout.Models;
using DeskWorkout.Services;

namespace DeskWorkout.ViewModels;

public partial class ExerciseHistoryViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private int _currentPage = 1;
    private const int PageSize = 20;

    public ExerciseHistoryViewModel(IApiService apiService)
    {
        _apiService = apiService;
    }

    public ObservableCollection<CompletionLog> Logs { get; } = new();

    [ObservableProperty]
    private bool _isRefreshing;

    [RelayCommand]
    private async Task LoadLogsAsync()
    {
        _currentPage = 1;
        Logs.Clear();
        var logs = await _apiService.GetCompletionLogsAsync(_currentPage, PageSize);
        foreach (var log in logs)
            Logs.Add(log);
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        await LoadLogsAsync();
        IsRefreshing = false;
    }

    [RelayCommand]
    private async Task AddExerciseAsync()
    {
        await Shell.Current.GoToAsync("addexercise");
    }

    [RelayCommand]
    private async Task LoadMoreAsync()
    {
        _currentPage++;
        var logs = await _apiService.GetCompletionLogsAsync(_currentPage, PageSize);
        foreach (var log in logs)
            Logs.Add(log);
    }
}
