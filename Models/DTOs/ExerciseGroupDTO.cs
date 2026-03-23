namespace GFY_GymForYou.Models.DTOs
{
    public class ExerciseGroupDTO
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Image { get; set; }
        public bool VipOnly { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool Status { get; set; }
        public int CategoryID { get; set; }
        public int? DifficultyLevel { get; set; }
        public int? Duration { get; set; }
    }
}
