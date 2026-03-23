using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models
{
    public class TrainerBooking
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int AccountID { get; set; }

        [Required]
        public int TrainerID { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        [Required]
        public int DurationMinutes { get; set; } = 60;

        public int? TimeSlotID { get; set; }

        [ForeignKey("TimeSlotID")]
        public TrainerTimeSlot TimeSlot { get; set; }

        [StringLength(1000)]
        public string? Note { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        [ForeignKey("AccountID")]
        public Account Account { get; set; }

        [ForeignKey("TrainerID")]
        public TrainerPT TrainerPT { get; set; }
    }
}
