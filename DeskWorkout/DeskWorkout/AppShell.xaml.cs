using DeskWorkout.Views;

namespace DeskWorkout
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("register", typeof(RegisterPage));
            Routing.RegisterRoute("exercisealert", typeof(ExerciseAlertPage));
            Routing.RegisterRoute("addexercise", typeof(AddExercisePage));
            Routing.RegisterRoute("createworkout", typeof(CreateWorkoutPage));
        }
    }
}
