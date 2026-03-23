using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models
{
    public class ScheduleEntry
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public int AccountId { get; set; }


        [Required]
        public string Title { get; set; }

        public string? Description { get; set; }

        [Required]
        public DayOfWeek Day { get; set; } // Monday → Sunday

        [Required]
        public TimeSpan TimeSlot { get; set; } // ví dụ: 10:00

        [Required]
        public DateTime WeekStart { get; set; } // VD: 2025-03-10 (thứ 2 của tuần)
    }
}
