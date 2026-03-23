using GFY_GymForYou.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace GFY_GymForYou.Models;

public partial class GymForYouDbContext : DbContext
{
	public GymForYouDbContext() { }

	public GymForYouDbContext(DbContextOptions<GymForYouDbContext> options) : base(options) { }

	public DbSet<Account> Accounts { get; set; }
	public DbSet<Role> Roles { get; set; }
	public DbSet<Wallet> Wallets { get; set; }
	public DbSet<Transaction> Transactions { get; set; }
	public DbSet<Blog> Blogs { get; set; }
	public DbSet<BlogComment> BlogComments { get; set; }
	public DbSet<Exercise> Exercises { get; set; }
	public DbSet<ExerciseCategory> ExerciseCategories { get; set; }
	public DbSet<MuscleGroup> MuscleGroups { get; set; }
	public DbSet<ExerciseMuscle> ExerciseMuscles { get; set; }
	public DbSet<AccountExercise> AccountExercises { get; set; }
	public DbSet<VipPackage> VipPackages { get; set; }
	public DbSet<AccountVipSubscription> AccountVipSubscriptions { get; set; }
	public DbSet<TrainerPT> TrainersPT { get; set; }
	public DbSet<TrainerDetails> TrainerDetails { get; set; }
	public DbSet<Conversation> Conversations { get; set; }
	public DbSet<Message> Messages { get; set; }
	public DbSet<TrainerHistory> TrainerHistory { get; set; }

	public DbSet<ExerciseGroup> ExerciseGroups { get; set; }
	public DbSet<ExerciseGroupExercises> ExerciseGroupExercises { get; set; }
	public DbSet<ExerciseGroupDetail> ExerciseGroupDetails { get; set; }

	public DbSet<Shop> Shops { get; set; }

	public DbSet<ShopCategory> ShopCategories { get; set; }

	public DbSet<Cart> Carts { get; set; }

	public DbSet<ShopPayment> ShopPayments { get; set; }

	public DbSet<Report> Reports { get; set; }

	public DbSet<Food> Foods { get; set; }

	public DbSet<NutritionGroup> NutritionGroups { get; set; }

	public DbSet<LocationMap> LocationMaps { get; set; }

	public DbSet<ExerciseDetail> ExerciseDetails { get; set; }

	public DbSet<ScheduleEntry> ScheduleEntries { get; set; }

	//moi
	public DbSet<Rating> Ratings { get; set; }
	public DbSet<TrainerTimeSlot> TrainerTimeSlots { get; set; }
	public DbSet<TrainerBooking> TrainerBookings { get; set; }

	public DbSet<BookingPayment> BookingPayments { get; set; }
	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<NutritionGroup>()
			.HasKey(g => g.Id);

		modelBuilder.Entity<NutritionGroup>()
			.HasMany(g => g.FoodItems)
			.WithOne(f => f.NutritionGroup)
			.HasForeignKey(f => f.NutritionGroupId);

		// Cấu hình cho Account
		modelBuilder.Entity<Account>().HasIndex(a => a.Mail).IsUnique();
		modelBuilder.Entity<Account>().HasIndex(a => a.Phone).IsUnique();
		modelBuilder.Entity<Account>().HasIndex(a => a.CCCD).IsUnique();

		// Cấu hình cho AccountExercise
		modelBuilder.Entity<AccountExercise>(entity =>
		{
			entity.HasKey(ae => ae.Id);
			entity.Property(ae => ae.Id).HasColumnName("ID");
			entity.Property(ae => ae.ExerciseGroupsID).HasColumnName("ExerciseGroupID");
			entity.HasOne(ae => ae.Account)
				  .WithMany()
				  .HasForeignKey(ae => ae.AccountID)
				  .OnDelete(DeleteBehavior.Cascade);
			entity.HasOne(ae => ae.ExerciseGroup)
				  .WithMany()
				  .HasForeignKey(ae => ae.ExerciseGroupsID)
				  .OnDelete(DeleteBehavior.Restrict);
		});
		// Thêm index cho AccountExercise
		modelBuilder.Entity<AccountExercise>().HasIndex(ae => new { ae.AccountID, ae.ExerciseGroupsID });

		modelBuilder.Entity<ExerciseMuscle>().HasKey(em => new { em.ExerciseID, em.MuscleID });
		modelBuilder.Entity<ExerciseGroupExercises>().HasKey(ege => ege.Id);

		modelBuilder.Entity<Report>()
			.HasOne(r => r.Account)
			.WithMany(a => a.Reports)
			.HasForeignKey(r => r.AccountID)
			.OnDelete(DeleteBehavior.Cascade);

		modelBuilder.Entity<AccountMap>()
		   .HasKey(am => new { am.AccountId, am.LocationMapId });

		modelBuilder.Entity<AccountMap>()
			.HasOne(am => am.Account)
			.WithMany(a => a.AccountMaps)
			.HasForeignKey(am => am.AccountId);

		modelBuilder.Entity<AccountMap>()
			.HasOne(am => am.LocationMap)
			.WithMany(l => l.AccountMaps)
			.HasForeignKey(am => am.LocationMapId);


		// Cấu hình cho BlogComment
		modelBuilder.Entity<BlogComment>()
			.HasOne(bc => bc.Blog)
			.WithMany(b => b.BlogComments)
			.HasForeignKey(bc => bc.BlogID)
			.OnDelete(DeleteBehavior.Cascade);

		modelBuilder.Entity<BlogComment>()
			.HasOne(bc => bc.Account)
			.WithMany(a => a.BlogComments)
			.HasForeignKey(bc => bc.AccountID)
			.OnDelete(DeleteBehavior.Restrict);

		// Cấu hình cho Conversation
		modelBuilder.Entity<Conversation>()
			.HasOne(c => c.Customer)
			.WithMany()
			.HasForeignKey(c => c.CustomerId)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<Conversation>()
			.HasOne(c => c.Trainer)
			.WithMany()
			.HasForeignKey(c => c.TrainerId)
			.OnDelete(DeleteBehavior.Restrict);

		// Cấu hình cho TrainerPT
		//modelBuilder.Entity<TrainerPT>()
		//    .HasOne(t => t.Account)
		//    .WithMany()
		//    .HasForeignKey(t => t.AccountID)
		//    .OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<TrainerPT>()
			.HasMany(t => t.TrainerDetails)
			.WithOne(td => td.TrainerPT)
			.HasForeignKey(td => td.TrainerId)
			.OnDelete(DeleteBehavior.Cascade);

		// Cấu hình cho TrainerHistory
		modelBuilder.Entity<TrainerHistory>()
			.HasOne(th => th.TrainerPT)
			.WithMany()
			.HasForeignKey(th => th.TrainerId)
			.OnDelete(DeleteBehavior.Cascade);

		modelBuilder.Entity<TrainerHistory>()
			.HasOne(th => th.Account)
			.WithMany()
			.HasForeignKey(th => th.AccountId)
			.OnDelete(DeleteBehavior.Restrict);

		// Relationships for ExerciseGroup
		modelBuilder.Entity<ExerciseGroup>()
			.HasOne(eg => eg.ExerciseCategory)
			.WithMany()
			.HasForeignKey(eg => eg.CategoryID)
			.OnDelete(DeleteBehavior.Restrict);

		// Relationships for ExerciseGroupExercises
		modelBuilder.Entity<ExerciseGroupExercises>()
			.HasOne(ege => ege.ExerciseGroup)
			.WithMany(eg => eg.ExerciseGroupExercises)
			.HasForeignKey(ege => ege.ExerciseGroupID)
			.OnDelete(DeleteBehavior.Cascade);

		modelBuilder.Entity<ExerciseGroupExercises>()
			.HasOne(ege => ege.Exercise)
			.WithMany()
			.HasForeignKey(ege => ege.ExerciseID)
			.OnDelete(DeleteBehavior.Restrict);

		// Relationships for AccountExercises
		//modelBuilder.Entity<AccountExercise>()
		//    .HasOne(ae => ae.Account)
		//    .WithMany()
		//    .HasForeignKey(ae => ae.AccountID)
		//    .OnDelete(DeleteBehavior.Cascade);

		//modelBuilder.Entity<AccountExercise>()
		//    .HasOne(ae => ae.ExerciseGroup)
		//    .WithMany()
		//    .HasForeignKey(ae => ae.ExerciseGroupsID)
		//    .OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<AccountExercise>()
	.HasOne(ae => ae.Account)
	.WithMany()
	.HasForeignKey(ae => ae.AccountID)
	.OnDelete(DeleteBehavior.Cascade);

		// Relationships for ExerciseGroupDetail
		modelBuilder.Entity<ExerciseGroupDetail>()
			.HasOne(egd => egd.ExerciseGroupExercises)
			.WithMany()
			.HasForeignKey(egd => egd.ExerciseGroupExercisesId)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<ExerciseGroupDetail>()
			.HasOne(egd => egd.AccountExercise)
			.WithMany()
			.HasForeignKey(egd => egd.AccountExerciseId)
			.OnDelete(DeleteBehavior.Restrict);

		// Cấu hình cho Exercise
		modelBuilder.Entity<Exercise>(entity =>
		{
			entity.HasKey(e => e.ID);
			entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
			entity.Property(e => e.Video).HasMaxLength(500);
			entity.Property(e => e.Description).HasMaxLength(500);
			entity.Property(e => e.Difficulty_level).HasMaxLength(50);
			entity.Property(e => e.Status).HasMaxLength(20);
			entity.HasMany(e => e.ExerciseDetails)
				  .WithOne(ed => ed.Exercise)
				  .HasForeignKey(ed => ed.ExerciseID)
				  .OnDelete(DeleteBehavior.Cascade);
		});

		// Cấu hình cho ExerciseDetail
		modelBuilder.Entity<ExerciseDetail>(entity =>
		{
			entity.HasKey(ed => ed.ID);
			entity.Property(ed => ed.ExerciseID).IsRequired();
			entity.Property(ed => ed.Description).HasMaxLength(500);
			entity.HasOne(ed => ed.Exercise)
				  .WithMany(e => e.ExerciseDetails)
				  .HasForeignKey(ed => ed.ExerciseID)
				  .OnDelete(DeleteBehavior.Cascade);
		});

		// Cấu hình cho Trainer (liên kết tới TrainerPT)
		modelBuilder.Entity<Rating>()
			.HasOne(r => r.Trainer)
			.WithMany(t => t.ReceivedRatings)
			.HasForeignKey(r => r.TrainerPTID)
			.OnDelete(DeleteBehavior.Restrict);

		// Cấu hình cho Customer (liên kết tới Account)
		modelBuilder.Entity<Rating>()
			.HasOne(r => r.CustomerAccount)
			.WithMany(a => a.SentRatings)
			.HasForeignKey(r => r.CustomerAccountID)
			.OnDelete(DeleteBehavior.Restrict);

		// Booking → TimeSlot (nullable)
		modelBuilder.Entity<TrainerBooking>()
			.HasOne(tb => tb.TimeSlot)
			.WithMany(ts => ts.Bookings)
			.HasForeignKey(tb => tb.TimeSlotID)
			.OnDelete(DeleteBehavior.SetNull); // hoặc Restrict

		// Booking → Account (duy nhất dùng Cascade)
		modelBuilder.Entity<TrainerBooking>()
			.HasOne(tb => tb.Account)
			.WithMany(a => a.TrainerBookings)
			.HasForeignKey(tb => tb.AccountID)
			.OnDelete(DeleteBehavior.Cascade); // ✅ GIỮ

		// Booking → TrainerPT
		modelBuilder.Entity<TrainerBooking>()
			.HasOne(tb => tb.TrainerPT)
			.WithMany(t => t.TrainerBookings)
			.HasForeignKey(tb => tb.TrainerID)
			.OnDelete(DeleteBehavior.Restrict); // ❌ KHÔNG Cascade nữa

		// TimeSlot → TrainerPT
		modelBuilder.Entity<TrainerTimeSlot>()
			.HasOne(ts => ts.TrainerPT)
			.WithMany(tp => tp.TimeSlots)
			.HasForeignKey(ts => ts.TrainerID)
			.OnDelete(DeleteBehavior.Restrict); // ❌ KHÔNG Cascade nữa

		// Dữ liệu mẫu cho Role
		modelBuilder.Entity<Role>().HasData(
			new Role { ID = 1, Name = "Admin" },
			new Role { ID = 2, Name = "Customer" },
			new Role { ID = 3, Name = "Trainer" },
			new Role { ID = 4, Name = "High Admin" }
		);

		// Dữ liệu mẫu cho Account
		modelBuilder.Entity<Account>().HasData(
			new Account
			{
				ID = 1,
				Fullname = "Truong Tran Long",
				Mail = "truongtranlong23@gmail.com",
				Phone = "0868984121",
				Password = "72111758bb4899eabb940e2f71f04539",
				RoleID = 1,
				Birthday = new DateTime(2003, 10, 30),
				Gender = "Male",
				CCCD = "086203003931",
				Address = "Quoi An, Vung Liem, Vinh Long",
				Status = "Active",
				CreateAt = new DateTime(2025, 4, 15),
				UpdateAt = new DateTime(2025, 4, 15)
			},
			new Account
			{
				ID = 2,
				Fullname = "Tran Huynh Thanh Truc",
				Mail = "tructhtce182088@fpt.edu.vn",
				Phone = "0949050904",
				Password = "72111758bb4899eabb940e2f71f04539",
				RoleID = 2,
				Birthday = new DateTime(2004, 9, 5),
				Gender = "Female",
				CCCD = "987654321",
				Address = "Hem 147, CMT8, Can Tho",
				Status = "Active",
				CreateAt = new DateTime(2025, 4, 15),
				UpdateAt = new DateTime(2025, 4, 15)
			},
			new Account
			{
				ID = 3,
				Fullname = "Le Nhat Truong",
				Mail = "truonglee2605@gmail.com",
				Phone = "0923456789",
				Password = "72111758bb4899eabb940e2f71f04539",
				RoleID = 3,
				Birthday = new DateTime(1988, 12, 25),
				Gender = "Male",
				CCCD = "112233445",
				Address = "789 Phan Xich Long, HCM",
				Status = "Active",
				CreateAt = new DateTime(2025, 4, 15),
				UpdateAt = new DateTime(2025, 4, 15)
			},
			new Account
			{
				ID = 4,
				Fullname = "Nguyen Huynh The Phong",
				Mail = "phongbigguy23@gmail.com",
				Phone = "0999999999",
				Password = "72111758bb4899eabb940e2f71f04539",
				RoleID = 3,
				Birthday = new DateTime(1988, 12, 25),
				Gender = "Male",
				CCCD = "142584958475",
				Address = "789 Phan Xich Long, HCM",
				Status = "Active",
				CreateAt = new DateTime(2025, 4, 15),
				UpdateAt = new DateTime(2025, 4, 15)
			}
		);

		// Dữ liệu mẫu cho Wallet
		modelBuilder.Entity<Wallet>().HasData(
			new Wallet { ID = 1, AccountID = 1, Balance = 10000000.00m },
			new Wallet { ID = 2, AccountID = 2, Balance = 10000000.00m },
			new Wallet { ID = 3, AccountID = 3, Balance = 10000000.00m }
		);

		// Dữ liệu mẫu cho VipPackage
		modelBuilder.Entity<VipPackage>().HasData(
			new VipPackage { ID = 1, Name = "Basic", Description = "Basic VIP Package with limited accesssssssss", Price = 10000, DurationDays = 30, CreateAt = new DateTime(2025, 4, 15) },
			new VipPackage { ID = 2, Name = "Premium", Description = "Premium VIP Package with extended features", Price = 20000, DurationDays = 60, CreateAt = new DateTime(2025, 4, 15) },
			new VipPackage { ID = 3, Name = "Pro", Description = "Pro VIP Package with full access and priority support", Price = 50000, DurationDays = 90, CreateAt = new DateTime(2025, 4, 15) }
		);

		// Dữ liệu mẫu cho ExerciseCategory
		modelBuilder.Entity<ExerciseCategory>().HasData(
			new ExerciseCategory { ID = 1, Name = "Cardio", Image = "image_link_1.jpg", Description = "Exercises focused on cardiovascular health" },
			new ExerciseCategory { ID = 2, Name = "Strength", Image = "image_link_2.jpg", Description = "Strength training exercises to build muscle" },
			new ExerciseCategory { ID = 3, Name = "Yoga", Image = "image_link_3.jpg", Description = "Exercises focused on flexibility and mindfulness" },
			new ExerciseCategory { ID = 4, Name = "Flexibility", Image = "image_link_4.jpg", Description = "Exercises to improve joint mobility and flexibility" },
			new ExerciseCategory { ID = 5, Name = "HIIT", Image = "image_link_5.jpg", Description = "High-Intensity Interval Training for quick workouts" }
		);


		// Dữ liệu mẫu cho Exercise
		modelBuilder.Entity<Exercise>().HasData(
			// New Exercises for CategoryID = 1 (Cardio)
			new Exercise { ID = 1, Name = "Jogging", CategoryID = 1, Video = "/img/jogging_video.mp4", Description = "A light cardio exercise for stamina", Difficulty_level = "Easy", Status = "Active" },
			new Exercise { ID = 2, Name = "Cycling", CategoryID = 1, Video = "/img/cycling_video.mp4", Description = "A cardio workout for lower body strength", Difficulty_level = "Medium", Status = "Active" },
			new Exercise { ID = 3, Name = "Jump Rope", CategoryID = 1, Video = "/img/jump_rope_video.mp4", Description = "A high-energy cardio exercise", Difficulty_level = "Medium", Status = "Active" },
			new Exercise { ID = 4, Name = "Swimming", CategoryID = 1, Video = "/img/swimming_video.mp4", Description = "A full-body cardio workout", Difficulty_level = "Medium", Status = "Active" },
			new Exercise { ID = 5, Name = "Brisk Walking", CategoryID = 1, Video = "/img/brisk_walking_video.mp4", Description = "A low-impact cardio exercise", Difficulty_level = "Easy", Status = "Active" },
			// New Exercises for CategoryID = 2 (Strength)
			new Exercise { ID = 6, Name = "Squats", CategoryID = 2, Video = "/img/squats_video.mp4", Description = "A strength exercise for lower body", Difficulty_level = "Medium", Status = "Active" },
			new Exercise { ID = 7, Name = "Bench Press", CategoryID = 2, Video = "/img/bench_press_video.mp4", Description = "A chest strength training exercise", Difficulty_level = "Hard", Status = "Active" },
			new Exercise { ID = 8, Name = "Deadlifts", CategoryID = 2, Video = "/img/deadlifts_video.mp4", Description = "A full-body strength exercise", Difficulty_level = "Hard", Status = "Active" },
			new Exercise { ID = 9, Name = "Pull-ups", CategoryID = 2, Video = "/img/pull_ups_video.mp4", Description = "An upper body strength exercise", Difficulty_level = "Hard", Status = "Active" },
			new Exercise { ID = 10, Name = "Lunges", CategoryID = 2, Video = "/img/lunges_video.mp4", Description = "A leg strength training exercise", Difficulty_level = "Medium", Status = "Active" },
			// New Exercises for CategoryID = 3 (Yoga)
			new Exercise { ID = 11, Name = "Tree Pose", CategoryID = 3, Video = "/img/tree_pose_video.mp4", Description = "A yoga pose for balance and focus", Difficulty_level = "Easy", Status = "Active" },
			new Exercise { ID = 12, Name = "Warrior II", CategoryID = 3, Video = "/img/warrior_ii_video.mp4", Description = "A yoga pose to strengthen legs", Difficulty_level = "Medium", Status = "Active" },
			new Exercise { ID = 13, Name = "Cat-Cow Pose", CategoryID = 3, Video = "/img/cat_cow_video.mp4", Description = "A yoga flow for spine flexibility", Difficulty_level = "Easy", Status = "Active" },
			new Exercise { ID = 14, Name = "Child's Pose", CategoryID = 3, Video = "/img/childs_pose_video.mp4", Description = "A resting yoga pose for relaxation", Difficulty_level = "Easy", Status = "Active" },
			new Exercise { ID = 15, Name = "Bridge Pose", CategoryID = 3, Video = "/img/bridge_pose_video.mp4", Description = "A yoga pose for back strength", Difficulty_level = "Medium", Status = "Active" },
			// New Exercises for CategoryID = 4 (Flexibility)
			new Exercise { ID = 16, Name = "Hamstring Stretch", CategoryID = 4, Video = "/img/hamstring_stretch_video.mp4", Description = "A stretch to improve leg flexibility", Difficulty_level = "Easy", Status = "Active" },
			new Exercise { ID = 17, Name = "Shoulder Stretch", CategoryID = 4, Video = "/img/shoulder_stretch_video.mp4", Description = "A stretch for upper body flexibility", Difficulty_level = "Easy", Status = "Active" },
			// New Exercises for CategoryID = 5 (HIIT)
			new Exercise { ID = 18, Name = "Burpees", CategoryID = 5, Video = "/img/burpees_video.mp4", Description = "A high-intensity full-body exercise", Difficulty_level = "Hard", Status = "Active" },
			new Exercise { ID = 19, Name = "Mountain Climbers", CategoryID = 5, Video = "/img/mountain_climbers_video.mp4", Description = "A fast-paced HIIT cardio exercise", Difficulty_level = "Hard", Status = "Active" }
		);

		// Dữ liệu mẫu cho MuscleGroup
		modelBuilder.Entity<MuscleGroup>().HasData(
			new MuscleGroup { ID = 1, Name = "Chest", Image = "/img/chest_image.jpg", Description = "Muscle group focusing on chest area" },
			new MuscleGroup { ID = 2, Name = "Legs", Image = "/img/legs_image.jpg", Description = "Muscle group focusing on leg muscles" },
			new MuscleGroup { ID = 3, Name = "Back", Image = "/img/back_image.jpg", Description = "Muscle group focusing on back muscles" },
			// New Muscle Groups
			new MuscleGroup { ID = 4, Name = "Shoulders", Image = "/img/shoulders_image.jpg", Description = "Muscle group focusing on shoulder area" },
			new MuscleGroup { ID = 5, Name = "Arms", Image = "/img/arms_image.jpg", Description = "Muscle group focusing on biceps and triceps" },
			new MuscleGroup { ID = 6, Name = "Abs", Image = "/img/abs_image.jpg", Description = "Muscle group focusing on abdominal muscles" },
			new MuscleGroup { ID = 7, Name = "Glutes", Image = "/img/glutes_image.jpg", Description = "Muscle group focusing on gluteal muscles" },
			new MuscleGroup { ID = 8, Name = "Calves", Image = "/img/calves_image.jpg", Description = "Muscle group focusing on calf muscles" },
			new MuscleGroup { ID = 9, Name = "Forearms", Image = "/img/forearms_image.jpg", Description = "Muscle group focusing on forearm muscles" },
			new MuscleGroup { ID = 10, Name = "Obliques", Image = "/img/obliques_image.jpg", Description = "Muscle group focusing on side abdominal muscles" },
			new MuscleGroup { ID = 11, Name = "Traps", Image = "/img/traps_image.jpg", Description = "Muscle group focusing on trapezius muscles" },
			new MuscleGroup { ID = 12, Name = "Lats", Image = "/img/lats_image.jpg", Description = "Muscle group focusing on latissimus dorsi muscles" },
			new MuscleGroup { ID = 13, Name = "Hamstrings", Image = "/img/hamstrings_image.jpg", Description = "Muscle group focusing on rear thigh muscles" }
		);

		// Dữ liệu mẫu cho Blog
		modelBuilder.Entity<Blog>().HasData(
			new Blog { ID = 1, Caption = "Fitness Tips for Beginners", Description = "There wasn't a whole lot he ", Image = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/blog-post-img-1.jpg", Video = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/blog-post-img-1.jpg", AccountID = 3, CreateDate = new DateTime(2025, 4, 15), Status = "Active" },
			new Blog { ID = 2, Caption = "Top Yoga Poses for Flexibility", Description = "The clowns had taken over. And yes, they were literally clowns. Over 100 had appeared out of a small VW bug that had been driven up to the bank. Now they were all inside and had taken it over.", Image = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/blog-post-img-3.jpg", Video = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/blog-post-img-3.jpg", AccountID = 2, CreateDate = new DateTime(2025, 4, 15), Status = "Active" },
			new Blog { ID = 3, Caption = "Healthy Eating for Muscle Gain", Description = "The clowns had taken over. And yes, they were literally clowns.", Image = "https://static.wixstatic.com/media/11062b_66083561ce8c4eee8eb75442e0ee0e60~mv2_d_5000_3333_s_4_2.jpg/v1/fit/w_2500,h_1330,al_c/11062b_66083561ce8c4eee8eb75442e0ee0e60~mv2_d_5000_3333_s_4_2.jpg", Video = "https://static.wixstatic.com/media/11062b_66083561ce8c4eee8eb75442e0ee0e60~mv2_d_5000_3333_s_4_2.jpg/v1/fit/w_2500,h_1330,al_c/11062b_66083561ce8c4eee8eb75442e0ee0e60~mv2_d_5000_3333_s_4_2.jpg", AccountID = 2, CreateDate = new DateTime(2025, 6, 15), Status = "Active" }
		);

		// Dữ liệu mẫu cho BlogComment
		modelBuilder.Entity<BlogComment>().HasData(
			new BlogComment { ID = 1, BlogID = 1, AccountID = 2, Content = "Nice", CreateDate = new DateTime(2025, 4, 16), Status = "Visible" },
			new BlogComment { ID = 2, BlogID = 2, AccountID = 3, Content = "Nice", CreateDate = new DateTime(2025, 4, 16), Status = "Visible" }
		);

		// Dữ liệu mẫu cho ExerciseMuscle
		modelBuilder.Entity<ExerciseMuscle>().HasData(
			// Exercises for CategoryID = 1 (Cardio)
			new ExerciseMuscle { ExerciseID = 1, MuscleID = 2 }, // Jogging - Legs
			new ExerciseMuscle { ExerciseID = 2, MuscleID = 2 }, // Cycling - Legs
			new ExerciseMuscle { ExerciseID = 3, MuscleID = 2 }, // Jump Rope - Legs
			new ExerciseMuscle { ExerciseID = 4, MuscleID = 2 }, // Swimming - Legs
			new ExerciseMuscle { ExerciseID = 5, MuscleID = 2 }, // Brisk Walking - Legs
																 // Exercises for CategoryID = 2 (Strength)
			new ExerciseMuscle { ExerciseID = 6, MuscleID = 1 }, // Squats - Chest
			new ExerciseMuscle { ExerciseID = 7, MuscleID = 1 }, // Bench Press - Chest
			new ExerciseMuscle { ExerciseID = 8, MuscleID = 3 }, // Deadlifts - Back
			new ExerciseMuscle { ExerciseID = 9, MuscleID = 5 }, // Pull-ups - Arms
			new ExerciseMuscle { ExerciseID = 10, MuscleID = 2 }, // Lunges - Legs
																  // Exercises for CategoryID = 3 (Yoga)
			new ExerciseMuscle { ExerciseID = 11, MuscleID = 4 }, // Tree Pose - Shoulders
			new ExerciseMuscle { ExerciseID = 12, MuscleID = 2 }, // Warrior II - Legs
			new ExerciseMuscle { ExerciseID = 13, MuscleID = 3 }, // Cat-Cow Pose - Back
			new ExerciseMuscle { ExerciseID = 14, MuscleID = 6 }, // Child's Pose - Abs
			new ExerciseMuscle { ExerciseID = 15, MuscleID = 3 }, // Bridge Pose - Back
																  // Exercises for CategoryID = 4 (Flexibility)
			new ExerciseMuscle { ExerciseID = 16, MuscleID = 2 }, // Hamstring Stretch - Legs
			new ExerciseMuscle { ExerciseID = 17, MuscleID = 4 }, // Shoulder Stretch - Shoulders
																  // Exercises for CategoryID = 5 (HIIT)
			new ExerciseMuscle { ExerciseID = 18, MuscleID = 6 }, // Burpees - Abs
			new ExerciseMuscle { ExerciseID = 19, MuscleID = 2 }  // Mountain Climbers - Legs
		);

		// Dữ liệu mẫu cho AccountExercise
		//modelBuilder.Entity<AccountExercise>().HasData(
		//    new AccountExercise { Id = 1, AccountID = 1, ExerciseGroupsID = 1 },
		//    new AccountExercise { Id = 2, AccountID = 2, ExerciseGroupsID = 2 },
		//    new AccountExercise { Id = 3, AccountID = 3, ExerciseGroupsID = 3 }
		//);

		// Sample data for ExerciseGroup
		modelBuilder.Entity<ExerciseGroup>().HasData(
			new ExerciseGroup
			{
				ID = 1,
				Name = "Full Body Strength",
				Description = "A full-body workout group designed to enhance muscle strength and improve endurance.",
				Image = "/img/full_body_strength.jpg",
				VipOnly = true,
				CreatedAt = new DateTime(2025, 6, 30),
				UpdatedAt = new DateTime(2025, 6, 30),
				Status = true,
				CategoryID = 2, // Strength
				DifficultyLevel = 2,
				Duration = 45
			},
			new ExerciseGroup
			{
				ID = 2,
				Name = "Core Burner",
				Description = "A workout group focused on abs and lower back to build a strong core.",
				Image = "/img/core_burner.jpg",
				VipOnly = true,
				CreatedAt = new DateTime(2025, 6, 30),
				UpdatedAt = new DateTime(2025, 6, 30),
				Status = true,
				CategoryID = 2, // Strength
				DifficultyLevel = 3,
				Duration = 30
			},
			new ExerciseGroup
			{
				ID = 3,
				Name = "Cardio Blast",
				Description = "High-intensity cardio workout group to burn calories and boost cardiovascular health.",
				Image = "/img/cardio_blast.jpg",
				VipOnly = true,
				CreatedAt = new DateTime(2025, 6, 30),
				UpdatedAt = new DateTime(2025, 6, 30),
				Status = true,
				CategoryID = 1, // Cardio
				DifficultyLevel = 1,
				Duration = 20
			},
			new ExerciseGroup
			{
				ID = 4,
				Name = "Yoga Flow",
				Description = "A calming yoga workout group to improve flexibility and mindfulness.",
				Image = "/img/yoga_flow.jpg",
				VipOnly = false,
				CreatedAt = new DateTime(2025, 6, 30),
				UpdatedAt = new DateTime(2025, 6, 30),
				Status = true,
				CategoryID = 3, // Yoga
				DifficultyLevel = 1,
				Duration = 40
			},
			new ExerciseGroup
			{
				ID = 5,
				Name = "Flexibility Stretch",
				Description = "A gentle workout group to enhance joint mobility and flexibility.",
				Image = "/img/flexibility_stretch.jpg",
				VipOnly = false,
				CreatedAt = new DateTime(2025, 6, 30),
				UpdatedAt = new DateTime(2025, 6, 30),
				Status = true,
				CategoryID = 4, // Flexibility
				DifficultyLevel = 1,
				Duration = 25
			},
			new ExerciseGroup
			{
				ID = 6,
				Name = "HIIT Challenge",
				Description = "A high-intensity interval training group for quick and effective workouts.",
				Image = "/img/hiit_challenge.jpg",
				VipOnly = true,
				CreatedAt = new DateTime(2025, 6, 30),
				UpdatedAt = new DateTime(2025, 6, 30),
				Status = true,
				CategoryID = 5, // HIIT
				DifficultyLevel = 3,
				Duration = 20
			}
		);

		modelBuilder.Entity<ExerciseGroupExercises>().HasData(
			// Exercises for Full Body Strength (ID = 1)
			new ExerciseGroupExercises { Id = 1, ExerciseGroupID = 1, ExerciseID = 6, Order = 1, Sets = 3, Reps = 12, RestTime = 60 }, // Squats
			new ExerciseGroupExercises { Id = 2, ExerciseGroupID = 1, ExerciseID = 7, Order = 2, Sets = 3, Reps = 10, RestTime = 60 }, // Bench Press
			new ExerciseGroupExercises { Id = 3, ExerciseGroupID = 1, ExerciseID = 8, Order = 3, Sets = 3, Reps = 8, RestTime = 90 },  // Deadlifts
			new ExerciseGroupExercises { Id = 4, ExerciseGroupID = 1, ExerciseID = 9, Order = 4, Sets = 3, Reps = 10, RestTime = 60 }, // Pull-ups
			new ExerciseGroupExercises { Id = 5, ExerciseGroupID = 1, ExerciseID = 10, Order = 5, Sets = 3, Reps = 12, RestTime = 60 }, // Lunges
																																		// Exercises for Core Burner (ID = 2)
			new ExerciseGroupExercises { Id = 6, ExerciseGroupID = 2, ExerciseID = 14, Order = 1, Sets = 3, Reps = null, RestTime = 30 }, // Child's Pose
			new ExerciseGroupExercises { Id = 7, ExerciseGroupID = 2, ExerciseID = 6, Order = 2, Sets = 3, Reps = 15, RestTime = 45 },  // Squats (core engagement)
			new ExerciseGroupExercises { Id = 8, ExerciseGroupID = 2, ExerciseID = 18, Order = 3, Sets = 3, Reps = 20, RestTime = 30 }, // Burpees (core focus)
																																		// Exercises for Cardio Blast (ID = 3)
			new ExerciseGroupExercises { Id = 9, ExerciseGroupID = 3, ExerciseID = 1, Order = 1, Sets = 3, Reps = 30, RestTime = 20 }, // Jogging
			new ExerciseGroupExercises { Id = 10, ExerciseGroupID = 3, ExerciseID = 2, Order = 2, Sets = 3, Reps = 30, RestTime = 20 }, // Cycling
			new ExerciseGroupExercises { Id = 11, ExerciseGroupID = 3, ExerciseID = 3, Order = 3, Sets = 3, Reps = 30, RestTime = 20 }, // Jump Rope
																																		// Exercises for Yoga Flow (ID = 4)
			new ExerciseGroupExercises { Id = 12, ExerciseGroupID = 4, ExerciseID = 11, Order = 1, Sets = 2, Reps = null, RestTime = 30 }, // Tree Pose
			new ExerciseGroupExercises { Id = 13, ExerciseGroupID = 4, ExerciseID = 12, Order = 2, Sets = 2, Reps = null, RestTime = 30 }, // Warrior II
			new ExerciseGroupExercises { Id = 14, ExerciseGroupID = 4, ExerciseID = 13, Order = 3, Sets = 2, Reps = null, RestTime = 30 }, // Cat-Cow Pose
																																		   // Exercises for Flexibility Stretch (ID = 5)
			new ExerciseGroupExercises { Id = 15, ExerciseGroupID = 5, ExerciseID = 16, Order = 1, Sets = 2, Reps = null, RestTime = 20 }, // Hamstring Stretch
			new ExerciseGroupExercises { Id = 16, ExerciseGroupID = 5, ExerciseID = 17, Order = 2, Sets = 2, Reps = null, RestTime = 20 }, // Shoulder Stretch
																																		   // Exercises for HIIT Challenge (ID = 6)
			new ExerciseGroupExercises { Id = 17, ExerciseGroupID = 6, ExerciseID = 18, Order = 1, Sets = 4, Reps = 15, RestTime = 15 }, // Burpees
			new ExerciseGroupExercises { Id = 18, ExerciseGroupID = 6, ExerciseID = 19, Order = 2, Sets = 4, Reps = 20, RestTime = 15 }  // Mountain Climbers
		);

		// modelBuilder.Entity<ExerciseGroupDetail>().HasData(
		//    new ExerciseGroupDetail
		//    {
		//        Id = 1,
		//        ExerciseGroupExercisesId = 1,
		//        AccountExerciseId = 1,
		//        Status = "Completed",

		//    },
		//    new ExerciseGroupDetail
		//    {
		//        Id = 2,
		//        ExerciseGroupExercisesId = 2,
		//        AccountExerciseId = 2,
		//        Status = "InProgress",

		//    },
		//    new ExerciseGroupDetail
		//    {
		//        Id = 3,
		//        ExerciseGroupExercisesId = 3,
		//        AccountExerciseId = 3,
		//        Status = "NotStarted",

		//    }
		//);

		// Dữ liệu mẫu cho AccountVipSubscription
		modelBuilder.Entity<AccountVipSubscription>().HasData(
			new AccountVipSubscription { ID = 1, AccountID = 2, PackageID = 1, Price = 10000, Description = "1 month", StartDate = new DateTime(2025, 4, 15), EndDate = new DateTime(2025, 7, 15), Status = "Active", OrderCode = "784934", StatusPayment = "PAID" },
			new AccountVipSubscription { ID = 2, AccountID = 3, PackageID = 2, Price = 20000, Description = "2 month", StartDate = new DateTime(2025, 4, 10), EndDate = new DateTime(2025, 6, 10), Status = "Inactive", OrderCode = "543754", StatusPayment = "PAID" },
			new AccountVipSubscription { ID = 3, AccountID = 4, PackageID = 2, Price = 20000, Description = "2 month", StartDate = new DateTime(2025, 5, 10), EndDate = new DateTime(2025, 7, 10), Status = "Active", OrderCode = "421575", StatusPayment = "PAID" },
			new AccountVipSubscription { ID = 4, AccountID = 3, PackageID = 1, Price = 10000, Description = "2 month", StartDate = new DateTime(2025, 6, 11), EndDate = new DateTime(2025, 6, 29), Status = "Inactive", OrderCode = "523132", StatusPayment = "PAID" }
		);

		//// Dữ liệu mẫu cho Transaction
		//modelBuilder.Entity<Transaction>().HasData(
		//    new Transaction { ID = 1, AccountID = 1, TransactionType = "Deposit", Amount = 500000.00m, TransactionDate = new DateTime(2025, 4, 15), Status = "Completed" },
		//    new Transaction { ID = 2, AccountID = 2, TransactionType = "Withdraw", Amount = 200000.00m, TransactionDate = new DateTime(2025, 4, 15), Status = "Completed" },
		//    new Transaction { ID = 3, AccountID = 3, TransactionType = "Purchase", Amount = 1000000.00m, TransactionDate = new DateTime(2025, 4, 15), Status = "Pending" },
		//    new Transaction { ID = 4, AccountID = 1, TransactionType = "Withdraw", Amount = 300000.00m, TransactionDate = new DateTime(2025, 4, 15), Status = "Completed" }
		//);

		// Sample data for TrainerPT
		modelBuilder.Entity<TrainerPT>().HasData(
			new TrainerPT
			{
				ID = 1,
				AccountID = 3,
				Name = "Nguyen Hoang Nam",
				Experience = "5 years of fitness training",
				CategoryPT = "Fitness",
				Workplace = "789 Phan Xich Long, HCM",
				CreateDate = new DateTime(2025, 4, 15),
				Status = "Active",
				Bio = "Started a career in fitness training.",
				Height = 175.0m,
				Weight = 72.0m,
				AvatarUrl = "/images/users/3ba5d032-7c9b-432e-8888-8ddf991e9326.jpg"
			},
			new TrainerPT
			{
				ID = 2,
				AccountID = 2,
				Name = "Nguyen Hoang Nam",
				Experience = "3 years of Yoga training",
				CategoryPT = "Yoga",
				Workplace = "789 Phan Xich Long, HCM",
				CreateDate = new DateTime(2025, 4, 15),
				Status = "Active",
				Bio = "Started a career in fitness training.",
				Height = 175.0m,
				Weight = 72.0m,
				AvatarUrl = "/images/users/3ba5d032-7c9b-432e-8888-8ddf991e9326.jpg"
			}
		);

		// Sample data for TrainerDetails
		modelBuilder.Entity<TrainerDetails>().HasData(
			new TrainerDetails { Id = 1, TrainerId = 1, Achievements = "Fitness Trainer Certification 2023", LastUpdated = new DateTime(2025, 1, 1) },
			new TrainerDetails { Id = 2, TrainerId = 1, Achievements = "Second Place in National Fitness Competition 2025", LastUpdated = new DateTime(2025, 5, 1) },
			new TrainerDetails { Id = 3, TrainerId = 2, Achievements = "Basic Yoga Certification 2023", LastUpdated = new DateTime(2025, 1, 1) },
			new TrainerDetails { Id = 4, TrainerId = 2, Achievements = "Silver Medal in International Yoga Competition 2025", LastUpdated = new DateTime(2025, 4, 15) }
		);

		// Dữ liệu mẫu cho Conversation
		modelBuilder.Entity<Conversation>().HasData(
			new Conversation
			{
				Id = 1,
				CustomerId = 2,
				TrainerId = 3,
				CreatedAt = new DateTime(2025, 5, 15)
			}
		);

		// Dữ liệu mẫu cho Message
		modelBuilder.Entity<Message>().HasData(
			new Message
			{
				Id = 1,
				ConversationId = 1,
				SenderId = 2,
				Content = "Chào anh Nam, em muốn hỏi về gói tập thể lực ạ!",
				SentAt = new DateTime(2025, 5, 15, 9, 30, 0),
				IsRead = true,
				IsDeleted = false
			},
			new Message
			{
				Id = 2,
				ConversationId = 1,
				SenderId = 3,
				Content = "Chào em Trúc, gói tập đó sẽ kéo dài 6 tuần và có hỗ trợ cá nhân nhé.",
				SentAt = new DateTime(2025, 5, 15, 9, 32, 0),
				IsRead = false,
				IsDeleted = false
			}
		);

		// Sample data for TrainerHistory
		modelBuilder.Entity<TrainerHistory>().HasData(
			new TrainerHistory
			{
				Id = 1,
				TrainerId = 1,
				Action = "Update",
				OldData = JsonSerializer.Serialize(new
				{
					ID = 1,
					Name = "Nguyen Hoang Nam",
					Experience = "5 years of fitness training",
					CategoryPT = "Fitness",
					Status = "Active",
					Bio = "Started a career in fitness training.",
					Height = 175.0m,
					Weight = 72.0m,
					Achievements = new List<string> { "Fitness Trainer Certification 2023" },
					AccountID = 3
				}),
				NewData = JsonSerializer.Serialize(new
				{
					ID = 1,
					Name = "Nguyen Hoang Nam",
					Experience = "6 years of fitness training",
					CategoryPT = "Fitness",
					Status = "Active",
					Bio = "Professional fitness trainer with 6 years of experience.",
					Height = 175.0m,
					Weight = 73.0m,
					Achievements = new List<string> { "Fitness Trainer Certification 2023", "Second Place in National Fitness Competition 2025" },
					AccountID = 3
				}),
				ChangeDate = new DateTime(2025, 5, 20, 10, 0, 0),
				AccountId = 3
			},
			new TrainerHistory
			{
				Id = 2,
				TrainerId = 2,
				Action = "Update",
				OldData = JsonSerializer.Serialize(new
				{
					ID = 2,
					Name = "Nguyen Hoang Nam",
					Experience = "3 years of Yoga training",
					CategoryPT = "Yoga",
					Status = "Active",
					Bio = "Started a career in fitness training.",
					Height = 175.0m,
					Weight = 72.0m,
					Achievements = new List<string> { "Basic Yoga Certification 2023" },
					AccountID = 3
				}),
				NewData = JsonSerializer.Serialize(new
				{
					ID = 2,
					Name = "Nguyen Hoang Nam",
					Experience = "4 years of Yoga training",
					CategoryPT = "Yoga",
					Status = "Active",
					Bio = "Yoga trainer with 4 years of experience.",
					Height = 175.0m,
					Weight = 72.5m,
					Achievements = new List<string> { "Basic Yoga Certification 2023", "Silver Medal in International Yoga Competition 2025" },
					AccountID = 3
				}),
				ChangeDate = new DateTime(2025, 5, 21, 14, 0, 0),
				AccountId = 3
			}
		);

		// Dữ liệu mẫu cho ShopCategory
		modelBuilder.Entity<ShopCategory>().HasData(
			new ShopCategory { Id = 1, Name = "Electronics", Description = "Category for electronic devices and gadgets", Status = "Active" },
			new ShopCategory { Id = 2, Name = "Clothing", Description = "Category for apparel and accessories", Status = "Active" },
			new ShopCategory { Id = 3, Name = "Sports", Description = "Category for sports equipment and gear", Status = "Active" },
			new ShopCategory { Id = 4, Name = "Supplements", Description = "Protein powders, vitamins, and other gym supplements", Status = "Active" },
	new ShopCategory { Id = 5, Name = "Gym Equipment", Description = "Equipment and tools for gym training", Status = "Active" },
	new ShopCategory { Id = 6, Name = "Activewear", Description = "Clothing for workout and training", Status = "Active" },
	new ShopCategory { Id = 7, Name = "Accessories", Description = "Fitness accessories like gloves, bottles, etc.", Status = "Active" },
	new ShopCategory { Id = 8, Name = "Nutrition", Description = "Healthy food and meal prep products", Status = "Active" }
		);

		// Dữ liệu mẫu cho Shop
		modelBuilder.Entity<Shop>().HasData(
		new Shop
		{
			Id = 1,
			CategoryId = 1,
			Name = "Black blouse",
			Description = "High-performance laptop for professionals",
			Weight = "2.5kg",
			Dimensions = "38x25x2.5 cm",
			Image = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-10.jpg",
			Price = 10000,
			Quantity = 15,
			Status = "Active"
		},
		new Shop
		{
			Id = 2,
			CategoryId = 2,
			Name = "Black Sweatshirt",
			Description = "Breathable t-shirt for workouts",
			Weight = "0.2kg",
			Dimensions = "50x70 cm",
			Image = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-7.jpg",
			Price = 11000,
			Quantity = 50,
			Status = "Active"
		},
		new Shop
		{
			Id = 3,
			CategoryId = 3,
			Name = "Gray Sweatshirt",
			Description = "Versatile dumbbell set for strength training",
			Weight = "10kg",
			Dimensions = "30x15x10 cm",
			Image = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-4.jpg",
			Price = 12000,
			Quantity = 20,
			Status = "Active"
		},
		new Shop
		{
			Id = 4,
			CategoryId = 4,
			Name = "Whey Protein",
			Description = "High-quality whey protein for muscle gain",
			Weight = "1kg",
			Dimensions = "20x30x10 cm",
			Image = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-10.jpg",
			Price = 13000,
			Quantity = 30,
			Status = "Active"
		},
new Shop
{
	Id = 5,
	CategoryId = 5,
	Name = "Adjustable Dumbbell Set",
	Description = "Compact and versatile dumbbells for home workouts",
	Weight = "20kg",
	Dimensions = "40x20x20 cm",
	Image = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-4.jpg",
	Price = 14000,
	Quantity = 15,
	Status = "Active"
},
new Shop
{
	Id = 6,
	CategoryId = 6,
	Name = "Men's Compression T-Shirt",
	Description = "Breathable and stretchable t-shirt for training",
	Weight = "0.3kg",
	Dimensions = "40x30x1 cm",
	Image = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-7.jpg",
	Price = 15000,
	Quantity = 50,
	Status = "Active"
},
new Shop
{
	Id = 7,
	CategoryId = 7,
	Name = "Lifting Gloves",
	Description = "Comfortable gloves to protect your hands during workouts",
	Weight = "0.2kg",
	Dimensions = "15x10x2 cm",
	Image = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-6.jpg",
	Price = 16000,
	Quantity = 80,
	Status = "Active"
},
new Shop
{
	Id = 8,
	CategoryId = 8,
	Name = "Meal Prep Containers Set",
	Description = "Reusable containers for healthy meal planning",
	Weight = "1kg",
	Dimensions = "30x25x10 cm",
	Image = "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-5.jpg",
	Price = 17000,
	Quantity = 40,
	Status = "Active"
}
	);

		//        modelBuilder.Entity<Cart>().HasData(
		//new Cart
		//{
		//    Id = 1,
		//    AccountId = 1,
		//    ShopId = 1,
		//    Name = "Wireless Mouse",
		//    Image = "mouse.jpg",
		//    Price = 250000,
		//    Quantity = 2
		//},
		//new Cart
		//{
		//    Id = 2,
		//    AccountId = 2,
		//    ShopId = 1,
		//    Name = "Bluetooth Headphones",
		//    Image = "headphones.jpg",
		//    Price = 750000,
		//    Quantity = 1
		//},
		//new Cart
		//{
		//    Id = 3,
		//    AccountId = 1,
		//    ShopId = 2,
		//    Name = "Running Shoes",
		//    Image = "shoes.jpg",
		//    Price = 1200000,
		//    Quantity = 1
		//}
		//);

		modelBuilder.Entity<ShopPayment>().HasData(
	new ShopPayment
	{
		Id = 1,
		AccountId = 1,
		Name = "Black blouse",
		Price = 10000,
		Description = "1",
		StartDate = new DateTime(2025, 6, 1),
		Status = "Active",
		OrderCode = "436575",
		StatusPayment = "PAID"
	},
	new ShopPayment
	{
		Id = 2,
		AccountId = 2,
		Name = "Black Sweatshirt",
		Price = 11000,
		Description = "1",
		StartDate = new DateTime(2025, 6, 3),
		Status = "Active",
		OrderCode = "523574",
		StatusPayment = "PAID"
	},
	new ShopPayment
	{
		Id = 3,
		AccountId = 3,
		Name = "Whey Protein",
		Price = 26000,
		Description = "2",
		StartDate = new DateTime(2025, 6, 3),
		Status = "Active",
		OrderCode = "537684",
		StatusPayment = "PAID"
	},
	new ShopPayment
	{
		Id = 4,
		AccountId = 1,
		Name = "Adjustable Dumbbell Set",
		Price = 14000,
		Description = "1",
		StartDate = new DateTime(2025, 6, 5),
		Status = "Active",
		OrderCode = "784934",
		StatusPayment = "PAID"
	}
);

		modelBuilder.Entity<Report>().HasData(
			new Report
			{
				Id = 1,
				AccountID = 2,
				Title = "Login button not working",
				Content = "When I click the login button, nothing happens on Chrome.",
				ReportType = "UI",
				ImageUrl = "/uploads/report1.png",
				CreateAt = DateTime.Now.AddDays(-2),
				IsResolved = false
			},
			new Report
			{
				Id = 2,
				AccountID = 2,
				Title = "API 500 error",
				Content = "Received HTTP 500 when calling /api/user/info.",
				ReportType = "API",
				CreateAt = DateTime.Now.AddDays(-1),
				IsResolved = true,
			}
		);

		modelBuilder.Entity<LocationMap>().HasData(
		   new LocationMap { Id = 1, RecommendLocation = "The New Gym", Status = "Active", City = "Can Tho", Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d833.5521130642672!2d105.75731334847116!3d10.013177663515506!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a0897dae6803f9%3A0x714a9d4f498266ca!2sThe%20New%20Gym!5e1!3m2!1svi!2s!4v1751459259786!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", CreateAt = new DateTime(2025, 5, 20) },
		   new LocationMap { Id = 2, RecommendLocation = "DK FITNESS CLUB", Status = "Active", City = "Can Tho", Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d888.8943619620588!2d105.76222376953413!3d10.013464420056769!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a089a6bff50281%3A0x5c1fe477c07fbf41!2sDK%20FITNESS%20CLUB!5e1!3m2!1svi!2s!4v1751459361079!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", CreateAt = new DateTime(2025, 5, 6) },
		   new LocationMap
		   {
			   Id = 3,
			   RecommendLocation = "Heros Fitness & Yoga",
			   Status = "Active",
			   City = "Ha Noi",
			   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d2089850.3336248603!2d104.23370227793178!3d21.05208744378445!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ab98368671b1%3A0x3ff3d5b0f8fe9d44!2sHeros%20Fitness%20%26%20Yoga!5e1!3m2!1svi!2s!4v1751564218108!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
			   CreateAt = new DateTime(2025, 5, 10)
		   },
		   new LocationMap { Id = 4, RecommendLocation = "California Fitness & Yoga Vincom", Status = "Active", City = "Can Tho", Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3555.4597022395083!2d105.7744709!3d10.0242046!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a08825b0a1071b%3A0x9a24d20e222e8a79!2zQ2FsaWZvcm5pYSBGaXRuZXNzICYgWW9nYSBWaW5jb20gWHXDom4gS2jDoW5oIEPhuqduIFRoxqE!5e1!3m2!1svi!2s!4v1751459428793!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", CreateAt = new DateTime(2025, 5, 5) },

		   new LocationMap
		   {
			   Id = 5,
			   RecommendLocation = "The New Gym",
			   Status = "Active",
			   City = "TP.HCM",
			   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62708.992781579786!2d106.65179807910154!3d10.78739500000002!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31752ff6ebd83439%3A0xac8aeb621fdb52c8!2sThe%20New%20Gym!5e0!3m2!1svi!2s!4v1751556195375!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
			   CreateAt = new DateTime(2025, 5, 18)
		   },

	   new LocationMap
	   {
		   Id = 6,
		   RecommendLocation = "Star Fitness Bitexco HCM",
		   Status = "Active",
		   City = "TP.HCM",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62708.87103653469!2d106.68221164999997!3d10.787978800000007!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x317528acd094c2e5%3A0x271278bdf6e6bcb7!2sStar%20Fitness%20Bitexco%20HCM!5e0!3m2!1svi!2s!4v1751556383463!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 22)
	   },

	   new LocationMap
	   {
		   Id = 7,
		   RecommendLocation = "Mvp Fitness Cau Giay",
		   Status = "Active",
		   City = "Ha Noi",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29790.30578381514!2d105.77407121658324!3d21.0411580973094!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ab4116115555%3A0xc21a0153bf103a58!2zTXZwIEZpdG5lc3MgQ-G6p3UgR2nhuqV5!5e0!3m2!1svi!2s!4v1751555538878!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 14)
	   },

	   new LocationMap
	   {
		   Id = 8,
		   RecommendLocation = "HD Fitness Center - Ngo Quyen",
		   Status = "Active",
		   City = "Da Nang",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61348.292901097324!2d108.21229084999999!3d16.051560849999998!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3142182b3838ff3f%3A0xce2d8f72746ffe2!2sHD%20Fitness%20Center%20-%20Ng%C3%B4%20Quy%E1%BB%81n!5e0!3m2!1svi!2s!4v1751556993486!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 5)
	   },

	   new LocationMap
	   {
		   Id = 9,
		   RecommendLocation = "FIT CENTER",
		   Status = "Active",
		   City = "TP.HCM",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62710.134194714235!2d106.63847777910159!3d10.781920099999999!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31752fc4051d475b%3A0xe516f404270ceaf3!2sFIT%20CENTER!5e0!3m2!1svi!2s!4v1751556436371!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 26)
	   },

	   new LocationMap
	   {
		   Id = 10,
		   RecommendLocation = "ONUS Private Fitness",
		   Status = "Active",
		   City = "Da Nang",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61348.292901097324!2d108.21229084999999!3d16.051560849999998!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31421923b93d02fd%3A0x727cb9e9bd616970!2sONUS%20Private%20Fitness!5e0!3m2!1svi!2s!4v1751557047944!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 6)
	   },

	   new LocationMap
	   {
		   Id = 11,
		   RecommendLocation = "Pro Gym HCM",
		   Status = "Active",
		   City = "TP.HCM",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62717.89878943063!2d106.59600097910159!3d10.744603300000007!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31752fceb506c041%3A0xecb6873cf77b02fb!2sPro%20Gym%20HCM!5e0!3m2!1svi!2s!4v1751556502984!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 13)
	   },

	   new LocationMap
	   {
		   Id = 12,
		   RecommendLocation = "Gym One",
		   Status = "Active",
		   City = "TP.HCM",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62708.87103653469!2d106.68221164999997!3d10.787978800000007!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31752f2fedc54bf9%3A0x2e7b7ebd766239f8!2sGym%20One!5e0!3m2!1svi!2s!4v1751556544748!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 22)
	   },

	   new LocationMap
	   {
		   Id = 13,
		   RecommendLocation = "FIT CENTER Su Van Hanh",
		   Status = "Active",
		   City = "TP.HCM",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62713.27979131198!2d106.63666827910156!3d10.766817700000011!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31752fe9d008e3d7%3A0x9e39c229d51e1fd7!2zRklUIENFTlRFUiBTxrAgVuG6oW4gSOG6oW5o!5e0!3m2!1svi!2s!4v1751556883101!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 9)
	   },

	   new LocationMap
	   {
		   Id = 14,
		   RecommendLocation = "PIG GYM",
		   Status = "Active",
		   City = "Da Nang",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61348.292901097324!2d108.21229084999999!3d16.051560849999998!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314219f28abcabc3%3A0xfdb6fbbf0e2f31fa!2sPIG%20GYM!5e0!3m2!1svi!2s!4v1751557122213!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 15)
	   },

	   new LocationMap
	   {
		   Id = 15,
		   RecommendLocation = "GYM Anh Thong - 335 Nguyen Van Cu",
		   Status = "Active",
		   City = "Can Tho",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d31429.198383639883!2d105.75011503955079!3d10.045729600000005!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a0899f0ceae017%3A0xf6f410184783d096!2zR1lNIEFuaCBUaMO0bmcgLSAzMzUgTmd1eeG7hW4gVsSDbiBD4bur!5e0!3m2!1svi!2s!4v1751558086808!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 15)
	   },

	   new LocationMap
	   {
		   Id = 16,
		   RecommendLocation = "43 Fitness and Yoga",
		   Status = "Active",
		   City = "Da Nang",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61348.292901097324!2d108.21229084999999!3d16.051560849999998!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314219d01bc84751%3A0xa873e78857d52edc!2s43%20Fitness%20and%20Yoga!5e0!3m2!1svi!2s!4v1751557209352!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 7)
	   },

	   new LocationMap
	   {
		   Id = 17,
		   RecommendLocation = "California Fitness & Yoga Da Nang",
		   Status = "Active",
		   City = "Da Nang",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61349.30924644612!2d108.19426640541982!3d16.048261445483412!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314219b5e84c6961%3A0xdb1c721c2636d055!2zQ2FsaWZvcm5pYSBGaXRuZXNzICYgWW9nYSDEkMOgIE7hurVuZw!5e0!3m2!1svi!2s!4v1751557284872!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 12)
	   },

	   new LocationMap
	   {
		   Id = 18,
		   RecommendLocation = "HPC Gym Studio",
		   Status = "Active",
		   City = "Ha Noi",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29790.30578381514!2d105.77407121658324!3d21.0411580973094!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ab625ec7bf6f%3A0x890b27df920a1e28!2sHPC%20Gym%20Studio!5e0!3m2!1svi!2s!4v1751555662893!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 4)
	   },

	   new LocationMap
	   {
		   Id = 19,
		   RecommendLocation = "Level Fitness - Trang An Complex",
		   Status = "Active",
		   City = "Ha Noi",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29791.52336636032!2d105.78557252883913!3d21.035069785061115!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ab4959f43995%3A0xa8ef3645edba0953!2sLevel%20Fitness%20-%20Trang%20An%20Complex!5e0!3m2!1svi!2s!4v1751555748278!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 12)
	   },

	   new LocationMap
	   {
		   Id = 20,
		   RecommendLocation = "HK Pilates Can Tho - CN Nguyen Trai",
		   Status = "Active",
		   City = "Can Tho",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d31430.631009257086!2d105.77196199999996!3d10.030976050000001!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a0635bed863cbd%3A0x32bcded46e5c1b88!2zSEsgUGlsYXRlcyBD4bqnbiBUaMahIC0gQ04gTmd1eeG7hW4gVHLDo2k!5e0!3m2!1svi!2s!4v1751558128344!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 20)
	   },

	   new LocationMap
	   {
		   Id = 21,
		   RecommendLocation = "MVP FITNESS Hongkong Tower - 01 Cau Giay",
		   Status = "Active",
		   City = "Ha Noi",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29791.52336636032!2d105.78557252883913!3d21.035069785061115!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ab07aaddec5f%3A0x328dbc6b94aab456!2sMVP%20FITNESS%20Hongkong%20Tower%20-%2001%20C%E1%BA%A7u%20Gi%E1%BA%A5y!5e0!3m2!1svi!2s!4v1751555902752!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 13)
	   },

	   new LocationMap
	   {
		   Id = 22,
		   RecommendLocation = "Home Fitness & Yoga",
		   Status = "Active",
		   City = "Ha Noi",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29791.52336636032!2d105.78557252883913!3d21.035069785061115!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135abe5dbe97cb1%3A0x8df57e5980a5def4!2sHome%20Fitness%20%26%20Yoga!5e0!3m2!1svi!2s!4v1751556095450!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 18)
	   },

	   new LocationMap
	   {
		   Id = 23,
		   RecommendLocation = "Gym Da Nang - Kfitness Center",
		   Status = "Active",
		   City = "Da Nang",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61349.51249312336!2d108.18396672280265!3d16.047601558021142!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31421bba1c3c68e5%3A0x6f891360b38a035a!2zUGjDsm5nIEd5bSDEkMOgIE7hurVuZyAtIEtmaXRuZXNzIENlbnRlcg!5e0!3m2!1svi!2s!4v1751557400485!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 15)
	   },

	   new LocationMap
	   {
		   Id = 24,
		   RecommendLocation = "StrongFit Private Fitness - Campus 1",
		   Status = "Active",
		   City = "Hai Phong",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29830.206298890418!2d106.6938629!3d20.840758549999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7b5debfb5ae1%3A0xfe83cb81a90eb8cc!2sStrongFit%20Private%20Fitness%20-%20C%C6%A1%20s%E1%BB%9F%201!5e0!3m2!1svi!2s!4v1751557581061!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 19)
	   },

	   new LocationMap
	   {
		   Id = 25,
		   RecommendLocation = "Pandora Fitness & Yoga Center - 20 Le Hong Phong",
		   Status = "Active",
		   City = "Hai Phong",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29830.206298890418!2d106.6938629!3d20.840758549999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7b6cab33a365%3A0x1dced765b2ef289!2sPandora%20Fitness%20%26%20Yoga%20Center%20-%2020%20L%C3%AA%20H%E1%BB%93ng%20Phong!5e0!3m2!1svi!2s!4v1751557648415!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 12)
	   },

	   new LocationMap
	   {
		   Id = 26,
		   RecommendLocation = "123 GYM Fitness & Yoga - 97 Bach Dang",
		   Status = "Active",
		   City = "Hai Phong",
		   Link = "X<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29830.206298890418!2d106.6938629!3d20.840758549999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7b6cab33a365%3A0x1dced765b2ef289!2sPandora%20Fitness%20%26%20Yoga%20Center%20-%2020%20L%C3%AA%20H%E1%BB%93ng%20Phong!5e0!3m2!1svi!2s!4v1751557648415!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 18)
	   },

	   new LocationMap
	   {
		   Id = 27,
		   RecommendLocation = "HyperCamp Fitness - Gym & Yoga",
		   Status = "Active",
		   City = "Hai Phong",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29830.206298890418!2d106.69386289999997!3d20.840758549999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7b96cd8af839%3A0x1f29bc0f4301db9c!2sHyperCamp%20Fitness%20-%20Gym%20%26%20Yoga!5e0!3m2!1svi!2s!4v1751557854567!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 22)
	   },

	   new LocationMap
	   {
		   Id = 28,
		   RecommendLocation = "Passio Fitness & Yoga Center",
		   Status = "Active",
		   City = "Hai Phong",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29826.110241881463!2d106.66234953955076!3d20.861415599999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7af449b86ce9%3A0xb55dddef62fc7039!2sPassio%20Fitness%20%26%20Yoga%20Center!5e0!3m2!1svi!2s!4v1751557901663!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 14)
	   },

	   new LocationMap
	   {
		   Id = 29,
		   RecommendLocation = "PT.Private Gym",
		   Status = "Active",
		   City = "Hai Phong",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29830.206298890418!2d106.69386290000003!3d20.840758549999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7bd792282ce5%3A0xf08e4c99c31876ad!2sPT.Private%20Gym!5e0!3m2!1svi!2s!4v1751557966915!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 4)
	   },

	   new LocationMap
	   {
		   Id = 30,
		   RecommendLocation = "Perfect Gym",
		   Status = "Active",
		   City = "Can Tho",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d31429.702531637697!2d105.75061413955075!3d10.040540200000004!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a08810ef634325%3A0xc1d0b64cb2811682!2sPerfect%20Gym!5e0!3m2!1svi!2s!4v1751558239286!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 9)
	   },
	   new LocationMap
	   {
		   Id = 31,
		   RecommendLocation = "Solo GYM",
		   Status = "Active",
		   City = "Vinh Long",
		   Link = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d31960.788500246188!2d105.94340922540154!3d10.252171502131237!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x310a9d2e0b2e189d%3A0xf2432824b42cc8af!2sSolo%20GYM!5e1!3m2!1svi!2s!4v1751565019569!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>",
		   CreateAt = new DateTime(2025, 5, 9)
	   }

	   );

		modelBuilder.Entity<AccountMap>().HasData(
		   new AccountMap { AccountId = 1, LocationMapId = 31 },
		   new AccountMap { AccountId = 2, LocationMapId = 30 },
		   new AccountMap { AccountId = 3, LocationMapId = 22 }
	   );

		// Sample data for ExerciseDetail
		modelBuilder.Entity<ExerciseDetail>().HasData(
			// ExerciseID = 1: Jogging (Cardio)
			new ExerciseDetail { ID = 1, ExerciseID = 1, Description = "Warm up with a 5-minute slow walk to prepare your muscles." },
			new ExerciseDetail { ID = 2, ExerciseID = 1, Description = "Begin jogging at a steady pace, keeping your posture upright." },
			new ExerciseDetail { ID = 3, ExerciseID = 1, Description = "Maintain even breathing and continue for the desired duration." },

			// ExerciseID = 2: Cycling (Cardio)
			new ExerciseDetail { ID = 4, ExerciseID = 2, Description = "Adjust your bike seat to a comfortable height." },
			new ExerciseDetail { ID = 5, ExerciseID = 2, Description = "Start pedaling at a moderate pace, keeping your knees soft." },
			new ExerciseDetail { ID = 6, ExerciseID = 2, Description = "Increase speed gradually and maintain for 10-15 minutes." },

			// ExerciseID = 3: Jump Rope (Cardio)
			new ExerciseDetail { ID = 7, ExerciseID = 3, Description = "Hold the rope handles with both hands, standing with feet together." },
			new ExerciseDetail { ID = 8, ExerciseID = 3, Description = "Swing the rope over your head and jump as it passes under your feet." },
			new ExerciseDetail { ID = 9, ExerciseID = 3, Description = "Continue jumping at a steady rhythm for 1-2 minutes." },

			// ExerciseID = 4: Swimming (Cardio)
			new ExerciseDetail { ID = 10, ExerciseID = 4, Description = "Enter the water and adjust to the temperature." },
			new ExerciseDetail { ID = 11, ExerciseID = 4, Description = "Start with a freestyle stroke, keeping your body streamlined." },
			new ExerciseDetail { ID = 12, ExerciseID = 4, Description = "Swim laps at a steady pace for 10-20 minutes." },

			// ExerciseID = 5: Brisk Walking (Cardio)
			new ExerciseDetail { ID = 13, ExerciseID = 5, Description = "Warm up with a slow walk for 3-5 minutes." },
			new ExerciseDetail { ID = 14, ExerciseID = 5, Description = "Walk briskly, swinging your arms naturally." },
			new ExerciseDetail { ID = 15, ExerciseID = 5, Description = "Maintain the pace for 20-30 minutes, focusing on breathing." },

			// ExerciseID = 6: Squats (Strength)
			new ExerciseDetail { ID = 16, ExerciseID = 6, Description = "Stand with feet shoulder-width apart, toes slightly outward." },
			new ExerciseDetail { ID = 17, ExerciseID = 6, Description = "Lower your hips as if sitting back into a chair, keeping knees over toes." },
			new ExerciseDetail { ID = 18, ExerciseID = 6, Description = "Push back up to the starting position, engaging your glutes." },

			// ExerciseID = 7: Bench Press (Strength)
			new ExerciseDetail { ID = 19, ExerciseID = 7, Description = "Lie on a bench with a barbell above your chest." },
			new ExerciseDetail { ID = 20, ExerciseID = 7, Description = "Grip the bar slightly wider than shoulder-width and lower it to your chest." },
			new ExerciseDetail { ID = 21, ExerciseID = 7, Description = "Push the bar back up until your arms are fully extended." },

			// ExerciseID = 8: Deadlifts (Strength)
			new ExerciseDetail { ID = 22, ExerciseID = 8, Description = "Stand with feet hip-width apart, barbell over mid-foot." },
			new ExerciseDetail { ID = 23, ExerciseID = 8, Description = "Bend at the hips and knees, gripping the bar with both hands." },
			new ExerciseDetail { ID = 24, ExerciseID = 8, Description = "Lift the bar by straightening your hips and knees, keeping back straight." },

			// ExerciseID = 9: Pull-ups (Strength)
			new ExerciseDetail { ID = 25, ExerciseID = 9, Description = "Hang from a bar with palms facing away, hands shoulder-width apart." },
			new ExerciseDetail { ID = 26, ExerciseID = 9, Description = "Pull your body up until your chin is above the bar." },
			new ExerciseDetail { ID = 27, ExerciseID = 9, Description = "Lower yourself back down with control to the starting position." },

			// ExerciseID = 10: Lunges (Strength)
			new ExerciseDetail { ID = 28, ExerciseID = 10, Description = "Stand upright with feet hip-width apart." },
			new ExerciseDetail { ID = 29, ExerciseID = 10, Description = "Step forward with one leg, lowering your hips until both knees are bent at 90 degrees." },
			new ExerciseDetail { ID = 30, ExerciseID = 10, Description = "Push back to the starting position and repeat with the other leg." },

// ExerciseID = 11: Tree Pose (Yoga)
new ExerciseDetail { ID = 31, ExerciseID = 11, Description = "Stand tall, shifting weight onto one leg.", img = "/img/yoga1.jpg" },
new ExerciseDetail { ID = 32, ExerciseID = 11, Description = "Place the sole of the other foot on your inner thigh or calf.", img = "/img/yoga2.jpg" },
new ExerciseDetail { ID = 33, ExerciseID = 11, Description = "Hold for 30 seconds, focusing on balance and breathing.", img = "/img/yoga3.jpg" },

			// ExerciseID = 12: Warrior II (Yoga)
			new ExerciseDetail { ID = 34, ExerciseID = 12, Description = "Step wide with one foot forward, bending the front knee." },
			new ExerciseDetail { ID = 35, ExerciseID = 12, Description = "Extend arms parallel to the floor, gazing over the front hand." },
			new ExerciseDetail { ID = 36, ExerciseID = 12, Description = "Hold the pose for 30-60 seconds, keeping hips open." },

			// ExerciseID = 13: Cat-Cow Pose (Yoga)
			new ExerciseDetail { ID = 37, ExerciseID = 13, Description = "Start on all fours with hands under shoulders and knees under hips." },
			new ExerciseDetail { ID = 38, ExerciseID = 13, Description = "Arch your back downward for Cow pose, lifting your head." },
			new ExerciseDetail { ID = 39, ExerciseID = 13, Description = "Round your back upward for Cat pose, tucking your chin, and repeat." },

			// ExerciseID = 14: Child's Pose (Yoga)
			new ExerciseDetail { ID = 40, ExerciseID = 14, Description = "Kneel on the floor, sitting back on your heels." },
			new ExerciseDetail { ID = 41, ExerciseID = 14, Description = "Lower your torso forward, extending arms in front." },
			new ExerciseDetail { ID = 42, ExerciseID = 14, Description = "Rest your forehead on the ground and breathe deeply for 1 minute." },

			// ExerciseID = 15: Bridge Pose (Yoga)
			new ExerciseDetail { ID = 43, ExerciseID = 15, Description = "Lie on your back with knees bent and feet flat on the floor." },
			new ExerciseDetail { ID = 44, ExerciseID = 15, Description = "Lift your hips toward the ceiling, engaging your glutes." },
			new ExerciseDetail { ID = 45, ExerciseID = 15, Description = "Hold for 30 seconds, then lower back down slowly." },

			// ExerciseID = 16: Hamstring Stretch (Flexibility)
			new ExerciseDetail { ID = 46, ExerciseID = 16, Description = "Sit with one leg extended and the other bent." },
			new ExerciseDetail { ID = 47, ExerciseID = 16, Description = "Reach toward your toes on the extended leg, keeping back straight." },
			new ExerciseDetail { ID = 48, ExerciseID = 16, Description = "Hold the stretch for 20-30 seconds, then switch legs." },

			// ExerciseID = 17: Shoulder Stretch (Flexibility)
			new ExerciseDetail { ID = 49, ExerciseID = 17, Description = "Stand or sit with a straight back." },
			new ExerciseDetail { ID = 50, ExerciseID = 17, Description = "Bring one arm across your body and hold with the opposite hand." },
			new ExerciseDetail { ID = 51, ExerciseID = 17, Description = "Hold for 20-30 seconds, then switch arms." },

			// ExerciseID = 18: Burpees (HIIT)
			new ExerciseDetail { ID = 52, ExerciseID = 18, Description = "Start in a standing position with feet shoulder-width apart." },
			new ExerciseDetail { ID = 53, ExerciseID = 18, Description = "Drop into a squat, place hands on the floor, and jump back to a plank." },
			new ExerciseDetail { ID = 54, ExerciseID = 18, Description = "Push up, jump back to squat, then leap upward with arms raised." },

			// ExerciseID = 19: Mountain Climbers (HIIT)
			new ExerciseDetail { ID = 55, ExerciseID = 19, Description = "Start in a plank position with hands under shoulders." },
			new ExerciseDetail { ID = 56, ExerciseID = 19, Description = "Quickly bring one knee toward your chest, then switch legs." },
			new ExerciseDetail { ID = 57, ExerciseID = 19, Description = "Continue alternating legs at a fast pace for 30-60 seconds." }
		);

		// Seed data for NutritionGroup
		modelBuilder.Entity<NutritionGroup>().HasData(
			new NutritionGroup
			{
				Id = "NG1",
				Name = "Vegetables",
				Description = "Foods primarily derived from plant sources, rich in vitamins and minerals."
			},
			new NutritionGroup
			{
				Id = "NG2",
				Name = "Fruits",
				Description = "Sweet and fleshy products of plants, often high in fiber and antioxidants."
			},
			new NutritionGroup
			{
				Id = "NG3",
				Name = "Proteins",
				Description = "Foods high in protein, essential for muscle growth and repair."
			},
			new NutritionGroup
			{
				Id = "NG4",
				Name = "Grains",
				Description = "Carbohydrate-rich foods derived from cereal crops."
			}
		);

		// Seed data for Food
		modelBuilder.Entity<Food>().HasData(
			new Food
			{
				Id = 1,
				Name = "Broccoli",
				NutritionGroupId = "NG1",
				Calories = 55,
				Protein = 3.7,
				Carbs = 11.2,
				Fat = 0.6,
				Description = "A green vegetable rich in fiber, vitamins C, K, and folate.",
				ImageUrl = "https://example.com/images/broccoli.jpg"
			},
			new Food
			{
				Id = 2,
				Name = "Apple",
				NutritionGroupId = "NG2",
				Calories = 95,
				Protein = 0.5,
				Carbs = 25.1,
				Fat = 0.3,
				Description = "A sweet, crisp fruit high in fiber and vitamin C.",
				ImageUrl = "https://example.com/images/apple.jpg"
			},
			new Food
			{
				Id = 3,
				Name = "Chicken Breast",
				NutritionGroupId = "NG3",
				Calories = 165,
				Protein = 31,
				Carbs = 0,
				Fat = 3.6,
				Description = "Lean meat high in protein and low in fat.",
				ImageUrl = "https://example.com/images/chicken_breast.jpg"
			},
			new Food
			{
				Id = 4,
				Name = "Brown Rice",
				NutritionGroupId = "NG4",
				Calories = 215,
				Protein = 5,
				Carbs = 45,
				Fat = 1.6,
				Description = "A whole grain rich in fiber and nutrients.",
				ImageUrl = "https://example.com/images/brown_rice.jpg"
			}
		);

		modelBuilder.Entity<Rating>().HasData(
		new Rating
		{
			RatingID = 1,
			TrainerPTID = 1, // Huấn luyện viên: Le Nhat Truong
			CustomerAccountID = 2, // Khách hàng: Tran Huynh Thanh Truc
			StarRating = 5,
			RatingDate = new DateTime(2025, 5, 16)
		},
		new Rating
		{
			RatingID = 2,
			TrainerPTID = 2, // Huấn luyện viên: Le Nhat Truong
			CustomerAccountID = 1, // Khách hàng: Truong Tran Long
			StarRating = 4,
			RatingDate = new DateTime(2025, 5, 17)
		}

	);
		modelBuilder.Entity<TrainerTimeSlot>().HasData(
				new TrainerTimeSlot
				{
					ID = 1,
					TrainerID = 1,
					Date = new DateTime(2025, 7, 18), // Thứ Hai, 21/07/2025
					DayOfWeek = DayOfWeek.Friday,
					StartTime = new TimeSpan(7, 0, 0), // 07:00
					EndTime = new TimeSpan(8, 30, 0),  // 08:30
					Price = 150000.00M, // 150,000 VNĐ
					Status = "Available",
					CreatedAt = DateTime.UtcNow
				},
				new TrainerTimeSlot
				{
					ID = 2,
					TrainerID = 1,
					Date = new DateTime(2025, 7, 22), // Thứ Hai, 21/07/2025
					DayOfWeek = DayOfWeek.Tuesday,
					StartTime = new TimeSpan(9, 0, 0), // 09:00
					EndTime = new TimeSpan(10, 30, 0), // 10:30
					Price = 150000.00M,
					Status = "Booked",
					CreatedAt = DateTime.UtcNow
				},
				new TrainerTimeSlot
				{
					ID = 3,
					TrainerID = 2,
					Date = new DateTime(2025, 7, 19), // Thứ Ba, 22/07/2025
					DayOfWeek = DayOfWeek.Saturday,
					StartTime = new TimeSpan(14, 0, 0), // 14:00
					EndTime = new TimeSpan(15, 30, 0),  // 15:30
					Price = 200000.00M,
					Status = "Available",
					CreatedAt = DateTime.UtcNow
				}
				);
		modelBuilder.Entity<TrainerBooking>().HasData(
				new TrainerBooking
				{
					ID = 1,
					AccountID = 2,
					TrainerID = 1,
					BookingDate = new DateTime(2025, 7, 21, 9, 0, 0), // Phù hợp với TimeSlot ID=2
					DurationMinutes = 90, // 1.5 giờ (phù hợp với TimeSlot 09:00-10:30)
					TimeSlotID = 2, // Liên kết với slot đã Booked
					Status = "Confirmed", // Trạng thái booking
					CreatedAt = DateTime.UtcNow
				},
				new TrainerBooking
				{
					ID = 2,
					AccountID = 2,
					TrainerID = 1,
					BookingDate = new DateTime(2025, 7, 22, 16, 0, 0), // Phù hợp với TimeSlot ID=4 (của TrainerID=2, nhưng để thử nghiệm, gán TrainerID=1)
					DurationMinutes = 90, // 1.5 giờ
					TimeSlotID = 3, // Liên kết với slot đã Booked
					Status = "Pending",
					CreatedAt = DateTime.UtcNow
				}
			);

		modelBuilder.Entity<BookingPayment>().HasData(
	new BookingPayment
	{
		Id = 1,
		AccountId = 1,
		TrainerTimeSlotId = 1,
		Name = "Black blouse",
		Price = 10000,
		Description = "1",
		StartDate = new DateTime(2025, 6, 1),
		Status = "Active",
		OrderCode = "436575",
		StatusPayment = "PAID"
	},
	new BookingPayment
	{
		Id = 2,
		AccountId = 2,
		TrainerTimeSlotId = 2,
		Name = "Black Sweatshirt",
		Price = 11000,
		Description = "1",
		StartDate = new DateTime(2025, 6, 3),
		Status = "Active",
		OrderCode = "523574",
		StatusPayment = "PAID"
	}
);

		base.OnModelCreating(modelBuilder);
	}
}