using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models;

public partial class Blog
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID { get; set; }

    [Required, StringLength(500)]
    public string Caption { get; set; }
	public string Description { get; set; }

	[StringLength(500)]
    public string Image { get; set; }

    [StringLength(500)]
    public string Video { get; set; }

    public int AccountID { get; set; }
    public DateTime? CreateDate { get; set; }

    [StringLength(20)]
    public string Status { get; set; }

    public Account Account { get; set; }
	public ICollection<BlogComment> BlogComments { get; set; }

}
