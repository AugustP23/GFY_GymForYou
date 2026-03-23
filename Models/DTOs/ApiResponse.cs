namespace GFY_GymForYou.Models.DTOs
{
	public class ApiResponse<T>
	{
		public string Code { get; set; }
		public T Result { get; set; }
	}

}
