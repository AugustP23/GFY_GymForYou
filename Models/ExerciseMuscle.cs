using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models
{
    public class ExerciseMuscle
    {
        public int ExerciseID { get; set; }

        public int MuscleID { get; set; }

        [ForeignKey("ExerciseID")]
        public Exercise Exercise { get; set; }

        [ForeignKey("MuscleID")]
        public MuscleGroup MuscleGroup { get; set; }
    }
}
