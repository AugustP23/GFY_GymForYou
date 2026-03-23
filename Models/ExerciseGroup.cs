namespace GFY_GymForYou.Models
{
    public class ExerciseGroup
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Image { get; set; }
        public bool VipOnly { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Status { get; set; }
        public int? CategoryID { get; set; }
        public int? DifficultyLevel { get; set; }
        public int? Duration { get; set; }

        // Navigation properties
        public ExerciseCategory? ExerciseCategory { get; set; }
        public MuscleGroup? MuscleGroup { get; set; }
        public ICollection<ExerciseGroupExercises> ExerciseGroupExercises { get; set; } = new List<ExerciseGroupExercises>();
    }
}
