using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models.DTOs
{
	public class BlogDTO
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ID { get; set; }

		[Required, StringLength(500)]
		public string Caption { get; set; }

		public string Description { get; set; }

		[StringLength(500)]
		public string Image { get; set; }

		[StringLength(500)]
		public string Video { get; set; }

		public int AccountID { get; set; }

		public string AuthorName { get; set; }

		public DateTime? CreateDate { get; set; }

		[StringLength(20)]
		public string Status { get; set; }

		public int CommentCount { get; set; }

		public List<BlogCommentDTO> Comments { get; set; }
	}
}
