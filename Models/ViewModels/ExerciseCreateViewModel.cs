using GFY_GymForYou.Models.DTOs;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GFY_GymForYou.Models.ViewModels
{
    public class ExerciseCreateViewModel
    {
        public ExerciseSimpleDTO Exercise { get; set; }
        public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> MuscleGroups { get; set; } = new List<SelectListItem>();
        public IFormFile VideoFile { get; set; } // Thêm thuộc tính này
    }
}
