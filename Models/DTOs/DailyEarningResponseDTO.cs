using System.Text.Json.Serialization;

namespace GFY_GymForYou.Models.DTOs
{
    public class DailyEarningResponseDTO
    {
        public DateTime Date { get; set; }
       
        public decimal Earning { get; set; }
        public int TransactionCount { get; set; }
    }
}