namespace GFY_GymForYou.Models.DTOs
{
    public class CartDTO
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public int ShopId { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string AccountFullname { get; set; }
       
    }
}
