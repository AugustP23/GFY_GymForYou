using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models
{
	public class BookingPayment
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		public int AccountId { get; set; }
		public int TrainerTimeSlotId { get; set; } // Thêm TrainerTimeSlotId để liên kết với lịch tập huấn luyện viên
		public string Name { get; set; }

		[Column(TypeName = "decimal(10,2)")]
		public decimal Price { get; set; }
		public string Description { get; set; }
		public DateTime StartDate { get; set; }

	    [StringLength(20)]
        public string Status { get; set; } = "Active";
		public string OrderCode { get; set; }
		public string StatusPayment { get; set; }
		public Account Account { get; set; }
	}
}
