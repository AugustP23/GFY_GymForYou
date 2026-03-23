namespace GFY_GymForYou.Models.DTOs
{
    public class DailyRangeEarningResponseDTO
    {
        public DateTime Date { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TransactionCount { get; set; }
    }
}
