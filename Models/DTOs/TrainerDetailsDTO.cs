namespace GFY_TrainerService.Models.DTOs
{
    public class TrainerDetailsDTO
    {
        public int Id { get; set; }

        public int TrainerId { get; set; }

        public DateTime LastUpdated { get; set; }

        public string Achievements { get; set; }
    }
}
