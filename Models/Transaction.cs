using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models;

public partial class Transaction
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ID { get; set; }

    public int AccountID { get; set; }

    [Required, StringLength(20)]
    public string TransactionType { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    public DateTime? TransactionDate { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    public Account Account { get; set; }
}
