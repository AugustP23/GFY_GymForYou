namespace GFY_GymForYou.Models.DTOs
{
    public class ShopDTO
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Weight { get; set; }
        public string Dimensions { get; set; }
        public string Image { get; set; }
        public int Price { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }

        public string CategoryName { get; set; }
    }
}
