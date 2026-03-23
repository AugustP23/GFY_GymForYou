namespace GFY_GymForYou.Models.DTOs
{
	public class ScheduleEntryDTO
	{
		public int Id { get; set; }
		public int AccountId {  get; set; }
		public string Title { get; set; }
		public string? Description { get; set; }
		public int Day { get; set; }
		public TimeSpan TimeSlot { get; set; }
		public DateTime WeekStart { get; set; }
	}

}
