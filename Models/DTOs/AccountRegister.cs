using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GFY_GymForYou.Models.DTOs
{
    public class AccountRegister
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter your full name")]
        [StringLength(100, ErrorMessage = "Full name must not exceed 100 characters")]
        public string Fullname { get; set; } = null!;

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Mail { get; set; } = null!;

        [JsonIgnore]
        [Required(ErrorMessage = "Please enter your phone number")]
        [RegularExpression(@"^(0[3|5|7|8|9])([0-9]{8})$", ErrorMessage = "Invalid Vietnamese phone number")]
        public string Phone { get; set; } = "0000000000";

        [Required(ErrorMessage = "Please enter your password")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "Password must contain at least one uppercase letter and one number")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please confirm your password")]
        [Compare("Password", ErrorMessage = "Password confirmation does not match")]
        public string ConfirmPassword { get; set; }

        [JsonIgnore]
        public int RoleId { get; set; } = 2;

        [Required(ErrorMessage = "Please select your birth date")]
        public DateTime? Birthday { get; set; }

        [Required(ErrorMessage = "Please select your gender")]
        [RegularExpression("^(Male|Female|Other)$", ErrorMessage = "Gender must be Male, Female, or Other")]
        public string Gender { get; set; }

        [JsonIgnore]
        [Required(ErrorMessage = "Please enter your national ID")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "ID must be exactly 12 digits")]
        public string Cccd { get; set; } = "000000000000";

        [JsonIgnore]
        [Required(ErrorMessage = "Please enter your address")]
        [StringLength(200, ErrorMessage = "Address must not exceed 200 characters")]
        public string Address { get; set; } = "None";

        [JsonIgnore]
        public string Status { get; set; } = "Active";

        [JsonIgnore]
        public DateTime? CreateAt { get; set; }

        [JsonIgnore]
        public DateTime? UpdateAt { get; set; }

        [JsonIgnore]
        public string? RefreshToken { get; set; } = null!;

        [JsonIgnore]
        public DateTime RefreshTokenExpiryTime { get; set; }

        [JsonIgnore]
        public int TokenVersion { get; set; }

        // [JsonIgnore]
        // public IFormFile ImgFile { get; set; }

        [JsonIgnore]
        public string? Img { get; set; }
    }
}
