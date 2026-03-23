namespace GFY_GymForYou.Models.DTOs
{
    public class ReportDTO
    {
        public int Id { get; set; }

        public int AccountID { get; set; }
        public string Title { get; set; }

        public string Content { get; set; }

        public string? ImageUrl { get; set; }

        public string ReportType { get; set; }

        public bool IsResolved { get; set; }

        public DateTime? CreateAt { get; set; } 

        public string? AccountMail { get; set; }
    }
}
