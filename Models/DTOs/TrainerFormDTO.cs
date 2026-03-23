using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models.DTOs
{
    public class TrainerFormDTO
    {
        public int ID { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        public int AccountID { get; set; }

        [StringLength(50)]
        public string Experience { get; set; }

        [StringLength(50)]
        public string CategoryPT { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        public DateTime CreateDate { get; set; }

        [StringLength(255)]
        public string AvatarUrl { get; set; }

        public string AccountFullname { get; set; }
        public string Mail { get; set; }
        public string Phone { get; set; }

        public string Bio { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public List<string> Achievements { get; set; } = new List<string>();
        public DateTime? Birthday { get; set; }

        public IFormFile AvatarFile { get; set; } // Dùng để nhận file từ form
    }
}
