namespace GFY_GymForYou.Models.DTOs
{
    public class ExerciseDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Video { get; set; }
        public string Description { get; set; }
        public string Difficulty_level { get; set; }
        public string Status { get; set; }
        public List<ExerciseMuscleDTO> ExerciseMuscles { get; set; } = new List<ExerciseMuscleDTO>();
        public List<string> MuscleGroups { get; set; } = new List<string>(); // Danh sách tên nhóm cơ

        public List<ExerciseDetailCreateOrUpdateDTO> ExerciseDetails { get; set; } = new List<ExerciseDetailCreateOrUpdateDTO>();

    }
}
