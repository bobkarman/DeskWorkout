using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeskWorkout.Models;
using DeskWorkout.Services;

namespace DeskWorkout.ViewModels;

public partial class TimerViewModel : ObservableObject
{
    private readonly ITimerService _timerService;
    private readonly IApiService _apiService;
    private int _intervalMinutes = 20;
    private int _currentExerciseIndex;

    public TimerViewModel(ITimerService timerService, IApiService apiService)
    {
        _timerService = timerService;
        _apiService = apiService;

        _timerService.Tick += OnTick;
        _timerService.TimerElapsed += OnTimerElapsed;

        TimeDisplay = FormatTime(TimeSpan.FromMinutes(_intervalMinutes));
        Progress = 1.0;
    }

    [ObservableProperty]
    private string _timeDisplay = "20:00";

    [ObservableProperty]
    private double _progress = 1.0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StartPauseText))]
    private bool _isRunning;

    public string StartPauseText => IsRunning ? "Pause" : "Start";

    public ObservableCollection<Workout> Workouts { get; } = new();

    [ObservableProperty]
    private Workout? _selectedWorkout;

    partial void OnSelectedWorkoutChanged(Workout? value)
    {
        _currentExerciseIndex = 0;
    }

    [RelayCommand]
    private async Task LoadSettingsAsync()
    {
        var settings = await _apiService.GetUserSettingsAsync();
        if (settings != null)
        {
            _intervalMinutes = settings.TimerIntervalMinutes;
            TimeDisplay = FormatTime(TimeSpan.FromMinutes(_intervalMinutes));
            Progress = 1.0;
        }

        var workouts = await _apiService.GetWorkoutsAsync();

        Workouts.Clear();
        Workouts.Add(new Workout { Id = 0, Name = "Random Exercises" });
        foreach (var w in workouts)
            Workouts.Add(w);

        SelectedWorkout ??= Workouts[0];
    }

    [RelayCommand]
    private void StartPause()
    {
        if (!IsRunning)
        {
            if (_timerService.Remaining <= TimeSpan.Zero)
            {
                _timerService.Start(_intervalMinutes);
            }
            else
            {
                _timerService.Resume();
            }
            IsRunning = true;
        }
        else
        {
            _timerService.Pause();
            IsRunning = false;
        }
    }

    [RelayCommand]
    private void Reset()
    {
        _timerService.Reset(_intervalMinutes);
        IsRunning = false;
        TimeDisplay = FormatTime(TimeSpan.FromMinutes(_intervalMinutes));
        Progress = 1.0;
    }

    public void AdvanceExerciseIndex()
    {
        if (SelectedWorkout is { Id: > 0, Exercises.Count: > 0 })
        {
            _currentExerciseIndex = (_currentExerciseIndex + 1) % SelectedWorkout.Exercises.Count;
        }
    }

    private void OnTick(object? sender, TimeSpan remaining)
    {
        TimeDisplay = FormatTime(remaining);
        var total = TimeSpan.FromMinutes(_intervalMinutes).TotalSeconds;
        Progress = total > 0 ? remaining.TotalSeconds / total : 0;
    }

    private async void OnTimerElapsed(object? sender, EventArgs e)
    {
        IsRunning = false;

        var workoutId = SelectedWorkout?.Id ?? 0;
        var exerciseIndex = _currentExerciseIndex;

        await Shell.Current.GoToAsync(
            $"exercisealert?workoutId={workoutId}&exerciseIndex={exerciseIndex}");

        AdvanceExerciseIndex();
    }

    private static string FormatTime(TimeSpan time)
    {
        return $"{(int)time.TotalMinutes:D2}:{time.Seconds:D2}";
    }
}
