using DeskWorkout.Services;

namespace DeskWorkout
{
    public partial class App : Application
    {
        private readonly IAuthService _authService;

        public App(IAuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());

            window.Created += async (s, e) =>
            {
                try
                {
                    var isLoggedIn = await _authService.IsLoggedInAsync();
                    if (isLoggedIn)
                    {
                        await Shell.Current.GoToAsync("//main/timer");
                    }
                    else
                    {
                        await Shell.Current.GoToAsync("//login");
                    }
                }
                catch
                {
                    await Shell.Current.GoToAsync("//login");
                }
            };

            return window;
        }
    }
}
