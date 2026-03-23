using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models
{
    public class TrainerHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TrainerId { get; set; }

        [Required]
        public string Action { get; set; }

        public string OldData { get; set; }

        public string NewData { get; set; }

        [Required]
        public DateTime ChangeDate { get; set; }

        [Required]
        public int AccountId { get; set; }

        public TrainerPT TrainerPT { get; set; } 
        public Account Account { get; set; } 
    }
}