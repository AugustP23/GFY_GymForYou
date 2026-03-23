namespace GFY_GymForYou.Models
{
	public class NutritionGroup
	{
		public string Id { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public ICollection<Food> FoodItems { get; set; }
	}

}
