using DeskWorkout.Models;

namespace DeskWorkout.Services;

public interface IApiService
{
    Task<AuthResponse?> RegisterAsync(string email, string password, string displayName);
    Task<AuthResponse?> LoginAsync(string email, string password);
    Task<List<Exercise>> GetExercisesAsync();
    Task<Exercise?> GetRandomExerciseAsync();
    Task<Exercise?> GetExerciseAsync(int id);
    Task<Exercise?> CreateExerciseAsync(string name, string description, string category, int defaultReps);
    Task<List<CompletionLog>> GetCompletionLogsAsync(int page = 1, int pageSize = 20);
    Task<CompletionLog?> LogCompletionAsync(int exerciseId, int reps, bool wasSkipped);
    Task<UserSettings?> GetUserSettingsAsync();
    Task<bool> UpdateUserSettingsAsync(int timerIntervalMinutes, bool notificationsEnabled);
    Task<List<Workout>> GetWorkoutsAsync();
    Task<Workout?> GetWorkoutAsync(int id);
    Task<Workout?> CreateWorkoutAsync(string name, List<int> exerciseIds);
    Task<bool> UpdateWorkoutAsync(int id, string name, List<int> exerciseIds);
    Task<bool> DeleteWorkoutAsync(int id);
}
