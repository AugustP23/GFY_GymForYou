using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace GFY_GymForYou.Models;

public partial class Subscribe
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID { get; set; }

    public int AccountID { get; set; }

    public int TrainerPTID { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [StringLength(20)]
    public string Status { get; set; } = "Pending";


    public Account Account { get; set; }
    public TrainerPT TrainerPT { get; set; }
}
