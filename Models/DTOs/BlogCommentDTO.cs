using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models.DTOs
{
	public class BlogCommentDTO
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ID { get; set; }

		[Required]
		public int BlogID { get; set; }

		[Required]
		public int AccountID { get; set; }

		[Required]
		[StringLength(1000)]
		public string Content { get; set; }

		public DateTime CreateDate { get; set; } = DateTime.Now;

		[StringLength(20)]
		public string Status { get; set; } // Visible, Hidden, Deleted
		public string AuthorName { get; set; } // Thêm tên người đăng từ Account
	}
}
