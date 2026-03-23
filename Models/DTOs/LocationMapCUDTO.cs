namespace GFY_GymForYou.Models.DTOs
{
    public class LocationMapCUDTO
    {
        public int Id { get; set; }
        public string RecommendLocation { get; set; }
        public string Status { get; set; }
        public string City { get; set; }
        public string? Link { get; set; }

        public DateTime? CreateAt { get; set; } = DateTime.UtcNow;
    }
}
