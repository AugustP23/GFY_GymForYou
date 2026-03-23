namespace GFY_GymForYou.Models.DTOs
{
	public class PaymentDTO
	{
		public class AccountVipSubscriptionDTO
		{
			public int ID { get; set; }
			public int AccountID { get; set; }
			public int PackageID { get; set; }
			public decimal Price { get; set; }
			public DateTime StartDate { get; set; }
			public DateTime? EndDate { get; set; }
			public string Status { get; set; }
			public string OrderCode { get; set; }
			public string StatusPayment { get; set; }
			public string CheckoutUrl { get; set; } // Thêm để trả về URL thanh toán

            public string VipPackageName { get; set; } // Tên gói VIP
            public string AccountFullName { get; set; } // Họ tên tài khoản

            public string Description { get; set; }
        }

		public class AccountVipSubscriptionCUDTO
		{
			public int ID { get; set; }
			public int AccountID { get; set; }
			public int PackageID { get; set; }
			public decimal Price { get; set; }
			public DateTime? StartDate { get; set; }
			public DateTime? EndDate { get; set; }
			public string Status { get; set; }
			public string OrderCode { get; set; }
			public string StatusPayment { get; set; }
			public string Description { get; set; } // Thêm để truyền vào PayOS
            public string CancelUrl { get; set; } // Thêm CancelUrl
            public string ReturnUrl { get; set; } // Thêm ReturnUrl
        }
	}
}
