namespace GFY_GymForYou.Models.DTOs
{
    public class MuscleGroupDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public IFormFile? ImageFile { get; set; } // For file upload
    }
}
