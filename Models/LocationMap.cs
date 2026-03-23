using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models
{
	public class LocationMap
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		public string RecommendLocation { get; set; }
		public string Status { get; set; }
		public string City { get; set; }
		public string? Link { get; set; }
		public DateTime CreateAt { get; set; }

		public ICollection<AccountMap> AccountMaps { get; set; }
	}
}
