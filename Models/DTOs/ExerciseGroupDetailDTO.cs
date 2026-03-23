namespace GFY_GymForYou.Models.DTOs
{
    public class ExerciseGroupDetailDTO
    {
        public int Id { get; set; }
        public int AccountExerciseId { get; set; }
        public int ExerciseGroupExercisesId { get; set; }
        public string Status { get; set; }
        
    }
}
