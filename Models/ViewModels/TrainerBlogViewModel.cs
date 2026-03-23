using GFY_GymForYou.Models.DTOs;

namespace GFY_GymForYou.Models.ViewModels
{
	public class TrainerBlogViewModel
	{
		public TrainerDTO Trainer { get; set; }
		public List<BlogDTO> Blogs { get; set; }
	}
}
