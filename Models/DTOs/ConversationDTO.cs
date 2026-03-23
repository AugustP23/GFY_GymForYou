namespace GFY_GymForYou.Models.DTOs
{
    public class ConversationDTO
    {
        public int Id { get; set; }

        public int OpponentId { get; set; }
        public string OpponentName { get; set; } = string.Empty;
        public string? OpponentImage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdateAt { get; set; } = DateTime.Now;

        public int UnreadCount { get; set; } 
    }
}
