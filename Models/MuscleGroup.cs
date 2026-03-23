using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models;

public partial class MuscleGroup
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; }

    [StringLength(500)]
    public string Image { get; set; }

    [StringLength(500)]
    public string Description { get; set; }

    public ICollection<ExerciseMuscle> ExerciseMuscles { get; set; }
}
