using DeskWorkout.ViewModels;

namespace DeskWorkout.Views;

public partial class WorkoutsPage : ContentPage
{
    private readonly WorkoutsViewModel _viewModel;

    public WorkoutsPage(WorkoutsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadWorkoutsCommand.ExecuteAsync(null);
    }
}
