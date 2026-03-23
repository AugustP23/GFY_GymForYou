using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models
{
    public class ExerciseGroupExercises
    {
        [Key]
        public int Id { get; set; }
        public int ExerciseGroupID { get; set; }
        public int ExerciseID { get; set; }
        public int Order { get; set; }
        public int? Sets { get; set; }
        public int? Reps { get; set; }
        public int? RestTime { get; set; }

        // Navigation properties
        public ExerciseGroup ExerciseGroup { get; set; } = null!;
        public Exercise Exercise { get; set; } = null!;
    }
}
