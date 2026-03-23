namespace GFY_GymForYou.Models.DTOs
{
    public class SurpriseDto
    {
        public int ID { get; set; }
        public int AccountID { get; set; }
        public string AccountName { get; set; }
        public string Mail { get; set; }
        public string Phone { get; set; }
        public int TrainerPTID { get; set; }
        public string TrainerName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
    }
}