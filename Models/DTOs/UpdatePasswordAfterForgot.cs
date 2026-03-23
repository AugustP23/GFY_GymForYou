namespace GFY_GymForYou.Models.DTOs
{
    public class UpdatePasswordAfterForgot
    {
        public string Password { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
