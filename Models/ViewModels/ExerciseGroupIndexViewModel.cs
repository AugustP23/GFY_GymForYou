namespace GFY_GymForYou.Models.ViewModels
{
    public class ExerciseGroupIndexViewModel
    {
        public List<ExerciseGroupViewModel> NormalGroups { get; set; } = new();
        public List<ExerciseGroupViewModel> YogaGroups { get; set; } = new();
    }
}
