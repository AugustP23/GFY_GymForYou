namespace GFY_GymForYou.Models.DTOs
{
	public class BMICalculatorDTO
	{
		public double? Weight { get; set; }
		public double? Height { get; set; }
		public int? Age { get; set; }
		public string? Sex { get; set; }
		public double ActivityFactor { get; set; }
	}
}
