namespace GFY_GymForYou.Models.DTOs
{
    public class CreateExerciseGroupDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int? CategoryID { get; set; }
        public string Description { get; set; }
        public bool VipOnly { get; set; }
        public string? Image { get; set; }
        public int? DifficultyLevel { get; set; }
        public bool Status { get; set; }
        public List<ExerciseGroupExercisesDTO> Exercises { get; set; }
    }
}
