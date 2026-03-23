using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models
{
    public class ShopPayment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int AccountId { get; set; }
		public string Name { get; set; }

		[Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public string Status { get; set; }
        public string OrderCode { get; set; }
        public string StatusPayment { get; set; }
        public Account Account { get; set; }
    }
}
