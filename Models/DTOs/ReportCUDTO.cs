namespace GFY_GymForYou.Models.DTOs
{
    public class ReportCUDTO
    {
        public int Id { get; set; }

        public int AccountID { get; set; }
        public string Title { get; set; }

        public string Content { get; set; }

        public string? ImageUrl { get; set; }

        public string ReportType { get; set; } = "Other";

        public bool IsResolved { get; set; } = false;

        public DateTime CreateAt { get; set; } = DateTime.Now;
    }
}
