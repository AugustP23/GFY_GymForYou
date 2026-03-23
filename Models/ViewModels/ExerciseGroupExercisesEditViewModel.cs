namespace GFY_GymForYou.Models.ViewModels
{
    public class ExerciseGroupExercisesEditViewModel
    {
        public int ExerciseId { get; set; }
        public int Sequence { get; set; } // Thay Order bằng Sequence để phân biệt
        public int NumberOfSets { get; set; } // Thay Sets bằng NumberOfSets
        public int Repetitions { get; set; } // Thay Reps bằng Repetitions
        public int RestDuration { get; set; } // Thay RestTime bằng RestDuration
    }
}
