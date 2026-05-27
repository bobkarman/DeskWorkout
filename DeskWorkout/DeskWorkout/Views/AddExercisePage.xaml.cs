using DeskWorkout.ViewModels;

namespace DeskWorkout.Views;

public partial class AddExercisePage : ContentPage
{
    public AddExercisePage(AddExerciseViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
