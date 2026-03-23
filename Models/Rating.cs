using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace GFY_GymForYou.Models
{
    public class Rating
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RatingID { get; set; }

        [Required]
        public int TrainerPTID { get; set; } // Huấn luyện viên phải có TrainerPT record

        [Required]
        public int CustomerAccountID { get; set; } // Người đánh giá là account

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars")]
        public int StarRating { get; set; }

        public DateTime RatingDate { get; set; } = DateTime.Now;

        [ForeignKey("TrainerPTID")]
        public TrainerPT Trainer { get; set; }

        [ForeignKey("CustomerAccountID")]
        public Account CustomerAccount { get; set; }
    }

}