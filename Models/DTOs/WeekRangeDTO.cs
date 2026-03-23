namespace GFY_GymForYou.Models.DTOs
{
    public class WeekRangeDTO
    {
        public DateTime Start { get; set; }
        public DateTime End => Start.AddDays(6);
    }
}
