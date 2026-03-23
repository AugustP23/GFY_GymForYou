using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using GFY_GymForYou.Models;

namespace GFY_GymForYou.Models
{
    public class TrainerDetails
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        [ForeignKey("TrainerPT")]
        public int TrainerId { get; set; }
        public DateTime LastUpdated { get; set; }
        [StringLength(500)]
        public string Achievements { get; set; }
        public TrainerPT TrainerPT { get; set; }
        [NotMapped]
        public List<string> AchievementsList
        {
            get => string.IsNullOrEmpty(Achievements) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(Achievements);
            set => Achievements = JsonSerializer.Serialize(value);
        }
    }
}
