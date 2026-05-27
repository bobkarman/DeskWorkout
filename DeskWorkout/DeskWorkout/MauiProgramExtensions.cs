using DeskWorkout.Services;
using DeskWorkout.ViewModels;
using DeskWorkout.Views;
using Microsoft.Extensions.Logging;

namespace DeskWorkout
{
    public static class MauiProgramExtensions
    {
        public static MauiAppBuilder UseSharedMauiApp(this MauiAppBuilder builder)
        {
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // HttpClient
            builder.Services.AddHttpClient("DeskWorkoutApi", client =>
            {
                // For Android emulator use 10.0.2.2, for physical device use actual IP
                // For local development on Windows/Mac, use localhost
#if ANDROID
                client.BaseAddress = new Uri("https://10.0.2.2:5001/");
#else
                client.BaseAddress = new Uri("https://localhost:7027/");
#endif
            }).ConfigurePrimaryHttpMessageHandler(() =>
            {
                // Allow self-signed certs in development
#if DEBUG
                return new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                };
#else
                return new HttpClientHandler();
#endif
            });

            // Services
            builder.Services.AddSingleton<ISecureStorageService, SecureStorageService>();
            builder.Services.AddSingleton<ITimerService, TimerService>();
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddTransient<IApiService, ApiService>();

            // ViewModels
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<TimerViewModel>();
            builder.Services.AddTransient<ExerciseAlertViewModel>();
            builder.Services.AddTransient<ExerciseHistoryViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();
            builder.Services.AddTransient<AddExerciseViewModel>();
            builder.Services.AddTransient<WorkoutsViewModel>();
            builder.Services.AddTransient<CreateWorkoutViewModel>();

            // Pages
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<TimerPage>();
            builder.Services.AddTransient<ExerciseAlertPage>();
            builder.Services.AddTransient<ExerciseHistoryPage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddTransient<AddExercisePage>();
            builder.Services.AddTransient<WorkoutsPage>();
            builder.Services.AddTransient<CreateWorkoutPage>();

            return builder;
        }
    }
}
