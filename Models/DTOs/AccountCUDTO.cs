using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GFY_GymForYou.Models.DTOs
{
    public class AccountCUDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your full name")]
        [StringLength(100, ErrorMessage = "Full name must not exceed 100 characters")]
        public string? Fullname { get; set; }

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Mail { get; set; }

        [Required(ErrorMessage = "Please enter your phone number")]
        [RegularExpression(@"^(0[3|5|7|8|9])+([0-9]{8})$", ErrorMessage = "Invalid Vietnamese phone number")]
        public string? Phone { get; set; }

        public string? Password { get; set; } = null!;

        public int RoleId { get; set; } = 2;

        [Required(ErrorMessage = "Please select your birth date")]
        public DateTime? Birthday { get; set; }

        [Required(ErrorMessage = "Please select your gender")]
        [RegularExpression("^(Male|Female|Other)$", ErrorMessage = "Gender must be Male, Female, or Other")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "Please enter your ID number")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "ID number must be exactly 12 digits")]
        public string? Cccd { get; set; }

        [Required(ErrorMessage = "Please enter your address")]
        [StringLength(200, ErrorMessage = "Address must not exceed 200 characters")]
        public string? Address { get; set; }

        public string? Status { get; set; }

        public DateTime? CreateAt { get; set; } = DateTime.Now;
        public DateTime? UpdateAt { get; set; } = DateTime.Now;

        [JsonIgnore]
        public string? RefreshToken { get; set; }

        [JsonIgnore]
        public DateTime RefreshTokenExpiryTime { get; set; } = DateTime.Now.AddDays(1);

        [JsonIgnore]
        public int TokenVersion { get; set; }

        [JsonIgnore]
        public IFormFile? ImgFile { get; set; }

        public string? Img { get; set; }
    }
}
