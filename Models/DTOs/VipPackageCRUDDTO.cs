using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models.DTOs
{
	public class VipPackageCRUDDTO
	{
		public int ID { get; set; }

		[Required, StringLength(100)]
		public string Name { get; set; }

		[StringLength(500)]
		public string Description { get; set; }

		[Column(TypeName = "decimal(10,2)")]
		public decimal Price { get; set; }

		public int DurationDays { get; set; }
		public DateTime? CreateAt { get; set; }
	}
}
