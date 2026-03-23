using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GFY_GymForYou.Models;

public partial class Account
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ID { get; set; }

    [Required, StringLength(100)]
    public string Fullname { get; set; }

    [Required, StringLength(500)]
    public string Mail { get; set; }

    [StringLength(50)]
    public string Phone { get; set; }

    [Required, StringLength(32)]
    public string Password { get; set; }

    public int RoleID { get; set; }

    public DateTime? Birthday { get; set; }

    [StringLength(10)]
    public string Gender { get; set; }

    [StringLength(50)]
    public string CCCD { get; set; }

    [StringLength(200)]
    public string Address { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = "Active";

    public DateTime? CreateAt { get; set; }
    public DateTime? UpdateAt { get; set; }

    public string? RefreshToken { get; set; }

    public DateTime RefreshTokenExpiryTime { get; set; }

    [StringLength(200)]
    public string? Img { get; set; }
    public int TokenVersion { get; set; }

    public Role Role { get; set; }
    public Wallet Wallet { get; set; }
    public ICollection<AccountExercise> AccountExercises { get; set; }
    public ICollection<AccountVipSubscription> VipSubscriptions { get; set; }
    public ICollection<Transaction> Transactions { get; set; }
    public ICollection<Blog> Blogs { get; set; }
	public ICollection<BlogComment> BlogComments { get; set; }

	public ICollection<TrainerPT> TrainersPT { get; set; }
    public ICollection<AccountMap> AccountMaps { get; set; }
    public ICollection<Report> Reports { get; set; }

    public ICollection<Rating> SentRatings { get; set; } // Đánh giá mà tài khoản này đã gửi (khách hàng)

    public ICollection<TrainerBooking> TrainerBookings { get; set; } = new List<TrainerBooking>();
}
