using DeskWorkout.ViewModels;

namespace DeskWorkout.Views;

public partial class ExerciseAlertPage : ContentPage
{
    private readonly ExerciseAlertViewModel _viewModel;

    public ExerciseAlertPage(ExerciseAlertViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadExerciseCommand.ExecuteAsync(null);
    }
}
