using DeskWorkout.ViewModels;

namespace DeskWorkout.Views;

public partial class TimerPage : ContentPage
{
    private readonly TimerViewModel _viewModel;

    public TimerPage(TimerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadSettingsCommand.ExecuteAsync(null);
    }
}
