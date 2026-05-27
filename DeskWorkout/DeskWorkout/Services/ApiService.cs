using System.Net.Http.Headers;
using System.Net.Http.Json;
using DeskWorkout.Models;

namespace DeskWorkout.Services;

public class ApiService : IApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ISecureStorageService _secureStorage;

    public ApiService(IHttpClientFactory httpClientFactory, ISecureStorageService secureStorage)
    {
        _httpClientFactory = httpClientFactory;
        _secureStorage = secureStorage;
    }

    private async Task<HttpClient> GetClientAsync()
    {
        var client = _httpClientFactory.CreateClient("DeskWorkoutApi");
        var token = await _secureStorage.GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return client;
    }

    public async Task<AuthResponse?> RegisterAsync(string email, string password, string displayName)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("DeskWorkoutApi");
            var response = await client.PostAsJsonAsync("api/auth/register", new { email, password, displayName });
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }
        catch (HttpRequestException) { }
        return null;
    }

    public async Task<AuthResponse?> LoginAsync(string email, string password)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("DeskWorkoutApi");
            var response = await client.PostAsJsonAsync("api/auth/login", new { email, password });
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }
        catch (HttpRequestException) { }
        return null;
    }

    public async Task<List<Exercise>> GetExercisesAsync()
    {
        try
        {
            var client = await GetClientAsync();
            var result = await client.GetFromJsonAsync<List<Exercise>>("api/exercises");
            return result ?? new List<Exercise>();
        }
        catch (HttpRequestException) { }
        return new List<Exercise>();
    }

    public async Task<Exercise?> GetRandomExerciseAsync()
    {
        try
        {
            var client = await GetClientAsync();
            var response = await client.GetAsync("api/exercises/random");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Exercise>();
        }
        catch (HttpRequestException) { }
        return null;
    }

    public async Task<Exercise?> GetExerciseAsync(int id)
    {
        try
        {
            var client = await GetClientAsync();
            var response = await client.GetAsync($"api/exercises/{id}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Exercise>();
        }
        catch (HttpRequestException) { }
        return null;
    }

    public async Task<Exercise?> CreateExerciseAsync(string name, string description, string category, int defaultReps)
    {
        try
        {
            var client = await GetClientAsync();
            var response = await client.PostAsJsonAsync("api/exercises", new { name, description, category, defaultReps });
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Exercise>();
        }
        catch (HttpRequestException) { }
        return null;
    }

    public async Task<List<CompletionLog>> GetCompletionLogsAsync(int page = 1, int pageSize = 20)
    {
        try
        {
            var client = await GetClientAsync();
            var result = await client.GetFromJsonAsync<List<CompletionLog>>($"api/completionlogs?page={page}&pageSize={pageSize}");
            return result ?? new List<CompletionLog>();
        }
        catch (HttpRequestException) { }
        return new List<CompletionLog>();
    }

    public async Task<CompletionLog?> LogCompletionAsync(int exerciseId, int reps, bool wasSkipped)
    {
        try
        {
            var client = await GetClientAsync();
            var response = await client.PostAsJsonAsync("api/completionlogs", new { exerciseId, reps, wasSkipped });
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<CompletionLog>();
        }
        catch (HttpRequestException) { }
        return null;
    }

    public async Task<UserSettings?> GetUserSettingsAsync()
    {
        try
        {
            var client = await GetClientAsync();
            var response = await client.GetAsync("api/usersettings");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<UserSettings>();
        }
        catch (HttpRequestException) { }
        return null;
    }

    public async Task<bool> UpdateUserSettingsAsync(int timerIntervalMinutes, bool notificationsEnabled)
    {
        try
        {
            var client = await GetClientAsync();
            var response = await client.PutAsJsonAsync("api/usersettings", new { timerIntervalMinutes, notificationsEnabled });
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException) { }
        return false;
    }

    public async Task<List<Workout>> GetWorkoutsAsync()
    {
        try
        {
            var client = await GetClientAsync();
            var result = await client.GetFromJsonAsync<List<Workout>>("api/workouts");
            return result ?? new List<Workout>();
        }
        catch (HttpRequestException) { }
        return new List<Workout>();
    }

    public async Task<Workout?> GetWorkoutAsync(int id)
    {
        try
        {
            var client = await GetClientAsync();
            var response = await client.GetAsync($"api/workouts/{id}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Workout>();
        }
        catch (HttpRequestException) { }
        return null;
    }

    public async Task<Workout?> CreateWorkoutAsync(string name, List<int> exerciseIds)
    {
        try
        {
            var client = await GetClientAsync();
            var response = await client.PostAsJsonAsync("api/workouts", new { name, exerciseIds });
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Workout>();
        }
        catch (HttpRequestException) { }
        return null;
    }

    public async Task<bool> UpdateWorkoutAsync(int id, string name, List<int> exerciseIds)
    {
        try
        {
            var client = await GetClientAsync();
            var response = await client.PutAsJsonAsync($"api/workouts/{id}", new { name, exerciseIds });
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException) { }
        return false;
    }

    public async Task<bool> DeleteWorkoutAsync(int id)
    {
        try
        {
            var client = await GetClientAsync();
            var response = await client.DeleteAsync($"api/workouts/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException) { }
        return false;
    }
}
