using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace GFY_GymForYou.Models.ViewModels
{
    public class ExerciseGroupViewModel
    {
        public int ID { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Category is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category")]
        public int CategoryID { get; set; }
        public bool Status { get; set; }
        public bool VipOnly { get; set; }
        [StringLength(200, ErrorMessage = "Image path cannot exceed 200 characters")]
        public string? Image {  get; set; }
        [Required(ErrorMessage = "Difficulty level is required")]
        [Range(1, 5, ErrorMessage = "Difficulty level must be between 1 and 5")]
        public int? DifficultyLevel { get; set; }
        public List<ExerciseGroupExercisesEditViewModel> Exercises { get; set; } = new List<ExerciseGroupExercisesEditViewModel>();
        public IFormFile ImageFile { get; set; } // Thêm thuộc tính này để upload ảnh
    }   
}
