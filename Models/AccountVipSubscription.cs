using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models;

public partial class AccountVipSubscription
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID { get; set; }

    public int AccountID { get; set; }
    public int PackageID { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Active";

    public string OrderCode { get; set; }

    public string StatusPayment { get; set; }

    public Account Account { get; set; }
    public VipPackage Package { get; set; }
}
