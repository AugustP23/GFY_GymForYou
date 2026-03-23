using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using GFY_GymForYou.Models;


namespace GFY_GymForYou.Models
{
    public class TrainerTimeSlot
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int TrainerID { get; set; }

        // Nếu là slot theo tuần (lặp), dùng DayOfWeek
        public DayOfWeek? DayOfWeek { get; set; }

        // Nếu là slot cho ngày cụ thể, dùng Date
        public DateTime? Date { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [StringLength(100)]
        public string? Note { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Available";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("TrainerID")]
        public TrainerPT TrainerPT { get; set; }

        public ICollection<TrainerBooking> Bookings { get; set; } = new List<TrainerBooking>();
    }

}
