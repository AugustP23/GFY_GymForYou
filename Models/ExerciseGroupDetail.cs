using Microsoft.Identity.Client;

namespace GFY_GymForYou.Models
{
    public class ExerciseGroupDetail
    {
        public int Id { get; set; }
        public int ExerciseGroupExercisesId { get; set; }
        public int AccountExerciseId { get; set; }
        public string Status { get; set; }
        public int Set { get; set; }
        // Navigation properties
        public ExerciseGroupExercises ExerciseGroupExercises { get; set; } = null!;
        public AccountExercise AccountExercise { get; set; } = null!;
    }
}
    
