using DeskWorkout.ViewModels;

namespace DeskWorkout.Views;

public partial class CreateWorkoutPage : ContentPage
{
    private readonly CreateWorkoutViewModel _viewModel;

    public CreateWorkoutPage(CreateWorkoutViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadExercisesCommand.ExecuteAsync(null);
    }
}
