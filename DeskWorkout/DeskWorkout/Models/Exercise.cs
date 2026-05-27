namespace DeskWorkout.Models;

public class Exercise
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int DefaultReps { get; set; }
    public bool IsPredefined { get; set; }
}
