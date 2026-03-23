using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GFY_GymForYou.Models;

namespace GFY_GymForYou.Models
{
    public class TrainerPT
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }

        public int AccountID { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }
        [StringLength(50)]
        public string Experience { get; set; }

        [StringLength(50)]
        public string CategoryPT { get; set; }
        [StringLength(100)]
        public string Workplace { get; set; }

        public DateTime? CreateDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        public Account Account { get; set; }

        [MaxLength]
        public string Bio { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal Height { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal Weight { get; set; }

        [StringLength(255)]
        public string? AvatarUrl { get; set; }
        public ICollection<Rating> ReceivedRatings { get; set; }
        public List<TrainerDetails> TrainerDetails { get; set; }
        public ICollection<TrainerBooking> TrainerBookings { get; set; } = new List<TrainerBooking>();
        public ICollection<TrainerTimeSlot> TimeSlots { get; set; } = new List<TrainerTimeSlot>();
    }
}