namespace GFY_GymForYou.Models.DTOs
{
    public class ExerciseGroupExercisesDTO
    {
        public int ExerciseGroupID { get; set; }
        public int ExerciseID { get; set; }
        public int Order { get; set; }
        public int? Sets { get; set; }
        public int? Reps { get; set; }
        public int? RestTime { get; set; }
        public ExerciseDTO Exercise { get; set; } = null!;
    }
}
