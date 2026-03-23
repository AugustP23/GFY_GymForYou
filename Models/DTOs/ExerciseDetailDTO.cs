using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models.DTOs;

public class ExerciseDetailDTO
{
    public int Id { get; set; }
    public int ExerciseId { get; set; }
    public string Description { get; set; }
    public ExerciseDTO Exercise { get; set; }
}

public class ExerciseDetailCreateOrUpdateDTO
{
    public int ID { get; set; }
    [Required]
    public int ExerciseID { get; set; }
    [StringLength(500)]
    public string Description { get; set; }
    [StringLength(500)]
    public string? img { get; set; }


}

public class ExerciseDetailVideoDTO
{
    public string Video { get; set; }
    public List<string> Steps { get; set; }
    public List<string>? ImgList { get; set; }
    public int Id { get; set; }
    public int CategoryID { get; set; }
    public string? img { get; set; } 

}