namespace GFY_GymForYou.Models.DTOs
{
    public class ExerciseSimpleDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int CategoryID { get; set; }
        public string Video { get; set; }
        public string Description { get; set; }
        public string Difficulty_level { get; set; }
        public string Status { get; set; }

        public List<int> MuscleGroupIDs { get; set; } = new List<int>();
        public List<ExerciseDetailCreateOrUpdateDTO> ExerciseDetails { get; set; } = new List<ExerciseDetailCreateOrUpdateDTO>();

    }
}
