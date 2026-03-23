using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models.ViewModels
{
    public class ExerciseGroupExercisesViewModel
    {
        public int ExerciseGroupID { get; set; }
        [Required(ErrorMessage = "Exercise is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid exercise")]
        public int ExerciseID { get; set; }
        [Required(ErrorMessage = "Order is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Order must be a positive number")]
        public int Order { get; set; }
        [Required(ErrorMessage = "Sets is required")]
        [Range(1, 100, ErrorMessage = "Sets must be between 1 and 100")]
        public int? Sets { get; set; }
        [Required(ErrorMessage = "Reps is required")]
        [Range(1, 100, ErrorMessage = "Reps must be between 1 and 100")]
        public int? Reps { get; set; }
        [Required(ErrorMessage = "Rest time is required")]
        [Range(0, 3600, ErrorMessage = "Rest time must be between 0 and 3600 seconds")]
        public int? RestTime { get; set; }
        public string Status { get; set; }
        public ExerciseViewModel Exercise { get; set; }
    }
}
