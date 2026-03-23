namespace GFY_GymForYou.Models.ViewModels
{
    public class ExerciseGroupDetailsViewModel
    {
        public ExerciseGroupViewModel ExerciseGroup { get; set; }
        public List<ExerciseGroupExercisesViewModel> Exercises { get; set; }
    }
}
