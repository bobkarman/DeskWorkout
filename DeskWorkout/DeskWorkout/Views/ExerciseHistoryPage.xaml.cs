using DeskWorkout.ViewModels;

namespace DeskWorkout.Views;

public partial class ExerciseHistoryPage : ContentPage
{
    private readonly ExerciseHistoryViewModel _viewModel;

    public ExerciseHistoryPage(ExerciseHistoryViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadLogsCommand.ExecuteAsync(null);
    }
}
