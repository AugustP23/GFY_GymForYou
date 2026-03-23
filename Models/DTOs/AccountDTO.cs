namespace GFY_GymForYou.Models.DTOs
{
    public class AccountDTO
    {
        public int Id { get; set; }

        public string Fullname { get; set; } = null!;

        public string Mail { get; set; } = null!;

        public string Phone { get; set; }

        public string Password { get; set; } = null!;

        public string RoleName { get; set; }

        public DateTime? Birthday { get; set; }

        public string Gender { get; set; }

        public string Cccd { get; set; }

        public string Address { get; set; }

        public string Status { get; set; }

        public DateTime? CreateAt { get; set; }

        public DateTime? UpdateAt { get; set; }

        public string? RefreshToken { get; set; }

        public DateTime? RefreshTokenExpiryTime { get; set; }

        public int TokenVersion { get; set; }
        public string? Img { get; set; }

    }
}
