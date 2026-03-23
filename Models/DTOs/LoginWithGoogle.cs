using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models.DTOs
{
    public class LoginWithGoogle
    {
        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Mail { get; set; }
    }
}
