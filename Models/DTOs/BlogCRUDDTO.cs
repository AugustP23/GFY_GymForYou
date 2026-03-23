using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models.DTOs
{
	public class BlogCRUDDTO
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ID { get; set; }

		[Required(ErrorMessage = "Caption is required.")]
		[StringLength(500, ErrorMessage = "Caption must not exceed 500 characters.")]
		public string Caption { get; set; }

		[StringLength(2000, ErrorMessage = "Description must not exceed 2000 characters.")]
		public string Description { get; set; }

		[StringLength(500, ErrorMessage = "Image URL must not exceed 500 characters.")]
		[RegularExpression(@"^https?://[^\s/$.?#].[^\s]*$", ErrorMessage = "Image must be a valid URL.")]
		public string Image { get; set; }

		[StringLength(500, ErrorMessage = "Video URL must not exceed 500 characters.")]
		[RegularExpression(@"^https?://[^\s/$.?#].[^\s]*$", ErrorMessage = "Video must be a valid URL.")]
		public string Video { get; set; }

		public int AccountID { get; set; }

		public DateTime? CreateDate { get; set; }

		[StringLength(20)]
		public string Status { get; set; }
	}
}
