using GFY_GymForYou.Models.DTOs;

namespace GFY_GymForYou.Models.ViewModels
{
    public class PagedSlotResult
    {
        public List<TrainerTimeSlotDTO> Items { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }

    }
}
