using CommunityToolkit.Mvvm.ComponentModel;

namespace DeskWorkout.Models;

public partial class SelectableExercise : ObservableObject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [ObservableProperty]
    private bool _isSelected;
}
