using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models;

public partial class Wallet
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ID { get; set; }

    public int AccountID { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Balance { get; set; } = 0.00m;

    public Account Account { get; set; }
}
