using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DeskWorkout.Services;

namespace DeskWorkout.ViewModels;

[QueryProperty(nameof(WorkoutId), "workoutId")]
[QueryProperty(nameof(ExerciseIndex), "exerciseIndex")]
public partial class ExerciseAlertViewModel : ObservableObject
{
    private readonly IApiService _apiService;
    private readonly ITimerService _timerService;
    private int _exerciseId;

    public ExerciseAlertViewModel(IApiService apiService, ITimerService timerService)
    {
        _apiService = apiService;
        _timerService = timerService;
    }

    public int WorkoutId { get; set; }
    public int ExerciseIndex { get; set; }

    [ObservableProperty]
    private string _exerciseName = string.Empty;

    [ObservableProperty]
    private string _exerciseDescription = string.Empty;

    [ObservableProperty]
    private int _reps;

    [ObservableProperty]
    private bool _isBusy;

    [RelayCommand]
    private async Task LoadExerciseAsync()
    {
        IsBusy = true;

        if (WorkoutId == 0)
        {
            var exercise = await _apiService.GetRandomExerciseAsync();
            if (exercise != null)
            {
                _exerciseId = exercise.Id;
                ExerciseName = exercise.Name;
                ExerciseDescription = exercise.Description;
                Reps = exercise.DefaultReps;
            }
        }
        else
        {
            var workout = await _apiService.GetWorkoutAsync(WorkoutId);
            if (workout != null && workout.Exercises.Count > 0)
            {
                var index = ExerciseIndex % workout.Exercises.Count;
                var workoutExercise = workout.Exercises[index];

                var exercise = await _apiService.GetExerciseAsync(workoutExercise.ExerciseId);
                if (exercise != null)
                {
                    _exerciseId = exercise.Id;
                    ExerciseName = exercise.Name;
                    ExerciseDescription = exercise.Description;
                    Reps = exercise.DefaultReps;
                }
            }
        }

        IsBusy = false;
    }

    [RelayCommand]
    private async Task MarkDoneAsync()
    {
        IsBusy = true;
        await _apiService.LogCompletionAsync(_exerciseId, Reps, wasSkipped: false);
        IsBusy = false;
        await GoBackAndRestart();
    }

    [RelayCommand]
    private async Task SkipAsync()
    {
        IsBusy = true;
        await _apiService.LogCompletionAsync(_exerciseId, 0, wasSkipped: true);
        IsBusy = false;
        await GoBackAndRestart();
    }

    private async Task GoBackAndRestart()
    {
        // Fetch latest settings for the interval
        var settings = await _apiService.GetUserSettingsAsync();
        int interval = settings?.TimerIntervalMinutes ?? 20;

        await Shell.Current.GoToAsync("..");

        // Auto-restart the timer
        _timerService.Start(interval);
    }
}
