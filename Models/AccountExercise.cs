using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models
{
    public class AccountExercise
    {
        [Key]
        public int Id { get; set; }
        public int AccountID { get; set; }
        public int ExerciseGroupsID { get; set; }

        public Account Account { get; set; }
        public ExerciseGroup ExerciseGroup { get; set; } = null!;
    }
}
