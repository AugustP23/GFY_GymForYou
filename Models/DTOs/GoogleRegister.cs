using System.Text.Json.Serialization;

namespace GFY_GymForYou.Models.DTOs
{
    public class GoogleRegister
    {
        public int Id { get; set; }

        public string Fullname { get; set; } = null!;

        public string Mail { get; set; } = null!;
        [JsonIgnore]

        public string Phone { get; set; } = "0000000000";

        public string Password { get; set; } = null!;

        [JsonIgnore]
        public int RoleId { get; set; } = 2;

        public DateTime? Birthday { get; set; }

        public string Gender { get; set; }
        [JsonIgnore]

        public string Cccd { get; set; } = "000000000000";
        [JsonIgnore]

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

        //[JsonIgnore]
        //public IFormFile ImgFile { get; set; }

        [JsonIgnore]
        public string? Img { get; set; }
    }
}
