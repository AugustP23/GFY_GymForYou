using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models;

public partial class Exercise
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; }

    public int CategoryID { get; set; }

    [StringLength(500)]
    public string Video { get; set; }

    [StringLength(500)]
    public string Description { get; set; }

    [StringLength(50)]
    public string Difficulty_level { get; set; }

    [StringLength(20)]
    public string Status { get; set; }

    public ExerciseCategory Category { get; set; }
    public ICollection<ExerciseMuscle> ExerciseMuscles { get; set; }
    public ICollection<AccountExercise> AccountExercises { get; set; }
    public virtual ICollection<ExerciseDetail> ExerciseDetails { get; set; }
}
