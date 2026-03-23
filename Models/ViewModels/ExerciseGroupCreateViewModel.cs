using Microsoft.AspNetCore.Mvc.Rendering;
using GFY_GymForYou.Models.DTOs;
using System.Collections.Generic;

namespace GFY_GymForYou.Models.ViewModels
{
    public class ExerciseGroupCreateViewModel
    {
        public CreateExerciseGroupDTO ExerciseGroup { get; set; } = new CreateExerciseGroupDTO();
        public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Exercises { get; set; } = new List<SelectListItem>();
        public List<int> SelectedExerciseIds { get; set; } = new List<int>(); // For multi-select
        public string? Description { get; set; }
        public List<ExerciseDetail> ExerciseDetails { get; set; } = new List<ExerciseDetail>();


    }

    public class ExerciseDetail
    {
        public int ExerciseID { get; set; }
        public int? Sets { get; set; }
        public int? Reps { get; set; }
        public int? RestTime { get; set; }
        public int Order { get; set; }
    }
}