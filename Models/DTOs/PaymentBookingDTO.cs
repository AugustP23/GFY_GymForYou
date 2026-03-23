namespace GFY_GymForYou.Models.DTOs
{
	public class PaymentBookingDTO
	{
		public class BookingPaymentDTO
		{
			public int Id { get; set; }
			public int AccountId { get; set; }
			public int TrainerTimeSlotId { get; set; } // Thêm TrainerTimeSlotId để liên kết với lịch tập huấn luyện viên
			public string Name { get; set; }
			public decimal Price { get; set; }
			public string Description { get; set; }
			public DateTime? StartDate { get; set; }
			public string Status { get; set; }
			public string OrderCode { get; set; }
			public string StatusPayment { get; set; }

			public string CheckoutUrl { get; set; } // Thêm để trả về URL thanh toán

			public string AccountFullName { get; set; }
		}



		public class BookingPaymentCUDTO
		{
			public int Id { get; set; }
			public int AccountId { get; set; }
			public int TrainerTimeSlotId { get; set; } // Thêm TrainerTimeSlotId để liên kết với lịch tập huấn luyện viên
			public string Name { get; set; }
			public decimal Price { get; set; }
			public string Description { get; set; }
			public DateTime? StartDate { get; set; }
			public string Status { get; set; }
			public string OrderCode { get; set; }
			public string StatusPayment { get; set; }

			public string CancelUrl { get; set; } // Thêm CancelUrl
			public string ReturnUrl { get; set; } // Thêm ReturnUrl



		}
	}
}
