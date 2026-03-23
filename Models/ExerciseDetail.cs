using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using GFY_GymForYou.Models;

namespace GFY_GymForYou.Models
{
    public class ExerciseDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        public int ExerciseID { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(500)]
        public string? img { get; set; }

        [ForeignKey("ExerciseID")]
        public Exercise Exercise { get; set; }

    }
}
