namespace GFY_GymForYou.Models.DTO
{
    public class FoodUpdateDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NutritionGroupId { get; set; }
        public double Calories { get; set; }
        public double Protein { get; set; }
        public double Carbs { get; set; }
        public double Fat { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
    }

}
