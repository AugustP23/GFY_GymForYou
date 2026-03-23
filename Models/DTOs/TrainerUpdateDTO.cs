using GFY_TrainerService.Models;
using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models.DTOs
{
    public class TrainerUpdateDTO
    {
        
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; }

        [StringLength(50, ErrorMessage = "Experience description cannot exceed 50 characters")]
        public string Experience { get; set; }

        [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s,]+$", ErrorMessage = "Category can only contain letters, spaces, and commas")]
        public string CategoryPT { get; set; }

        [StringLength(100)]
        public string Workplace { get; set; }
        public string Status { get; set; }

        [StringLength(500, ErrorMessage = "Bio cannot exceed 500 characters")]
        public string Bio { get; set; }

        [Range(140, 220, ErrorMessage = "Height must be between 140 and 220 cm")]
        public decimal Height { get; set; }

        [Range(45, 150, ErrorMessage = "Weight must be between 45 and 150 kg")]
        public decimal Weight { get; set; }

        [StringLength(255, ErrorMessage = "Avatar URL cannot exceed 255 characters")]
        [Url(ErrorMessage = "Invalid URL format for Avatar")]
        public string? AvatarUrl { get; set; }

     
        public IFormFile AvatarFile { get; set; }

        [MaxLength(10, ErrorMessage = "Cannot have more than 10 achievements")]
        public List<string> Achievements { get; set; } = new List<string>();

        
        public int AccountID { get; set; }
    }
}