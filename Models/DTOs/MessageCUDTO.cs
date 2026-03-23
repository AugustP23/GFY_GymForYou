namespace GFY_GymForYou.Models.DTOs
{
    public class MessageCUDTO
    {
        public int ConversationId { get; set; }
        public int SenderId { get; set; }
        public string SenderRole { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public int TrainerId { get; set; }
        public int CustomerId { get; set; }

    }
}
