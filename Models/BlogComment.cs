using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models
{
	public class BlogComment
	{
		[Key]
		public int ID { get; set; }  // Primary key

		public int BlogID { get; set; }

		public int AccountID { get; set; }

		[Required]
		[StringLength(1000)]
		public string Content { get; set; }

		public DateTime CreateDate { get; set; } = DateTime.Now;

		[StringLength(20)]
		public string Status { get; set; } = "Visible"; // Visible, Hidden, Deleted

		// Navigation Properties
		public Blog Blog { get; set; }

		public Account Account { get; set; }
	}
}
