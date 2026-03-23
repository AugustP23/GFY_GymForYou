using GFY_GymForYou.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models
{
    public class Conversation
    {
        [Key]
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public int TrainerId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Message> Messages { get; set; }

        [ForeignKey("CustomerId")]
        public Account Customer { get; set; }

        [ForeignKey("TrainerId")]
        public Account Trainer { get; set; }
    }
}
