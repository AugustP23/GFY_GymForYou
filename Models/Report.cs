using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models
{
    public class Report
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int AccountID { get; set; }
        [ForeignKey("AccountID")]
        public Account Account { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [StringLength(200)]
        public string? ImageUrl { get; set; }

        [StringLength(100)]
        public string ReportType { get; set; } = "Other";

        public bool IsResolved { get; set; } = false;

        public DateTime CreateAt { get; set; } = DateTime.Now;

    }
}
