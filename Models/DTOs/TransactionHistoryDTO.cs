namespace GFY_GymForYou.Models.DTOs
{
    public class TransactionHistoryDTO
    {
        public string TransactionType { get; set; }
        public decimal Amount { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string Status { get; set; }
    }

}
