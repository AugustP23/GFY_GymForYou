using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GFY_GymForYou.Migrations
{
    /// <inheritdoc />
    public partial class Migration1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExerciseCategories",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExerciseCategories", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "LocationMaps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecommendLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationMaps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MuscleGroups",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuscleGroups", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "NutritionGroups",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NutritionGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ScheduleEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Day = table.Column<int>(type: "int", nullable: false),
                    TimeSlot = table.Column<TimeSpan>(type: "time", nullable: false),
                    WeekStart = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ShopCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VipPackages",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VipPackages", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Exercises",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CategoryID = table.Column<int>(type: "int", nullable: false),
                    Video = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Difficulty_level = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exercises", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Exercises_ExerciseCategories_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "ExerciseCategories",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExerciseGroups",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VipOnly = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CategoryID = table.Column<int>(type: "int", nullable: true),
                    DifficultyLevel = table.Column<int>(type: "int", nullable: true),
                    Duration = table.Column<int>(type: "int", nullable: true),
                    MuscleGroupID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExerciseGroups", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ExerciseGroups_ExerciseCategories_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "ExerciseCategories",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExerciseGroups_MuscleGroups_MuscleGroupID",
                        column: x => x.MuscleGroupID,
                        principalTable: "MuscleGroups",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Foods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NutritionGroupId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Calories = table.Column<double>(type: "float", nullable: false),
                    Protein = table.Column<double>(type: "float", nullable: false),
                    Carbs = table.Column<double>(type: "float", nullable: false),
                    Fat = table.Column<double>(type: "float", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Foods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Foods_NutritionGroups_NutritionGroupId",
                        column: x => x.NutritionGroupId,
                        principalTable: "NutritionGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    Fullname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Mail = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    RoleID = table.Column<int>(type: "int", nullable: false),
                    Birthday = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CCCD = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Img = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TokenVersion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Accounts_Roles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "Roles",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Shops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Weight = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dimensions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Shops_ShopCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ShopCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExerciseDetails",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExerciseID = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    img = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExerciseDetails", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ExerciseDetails_Exercises_ExerciseID",
                        column: x => x.ExerciseID,
                        principalTable: "Exercises",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExerciseMuscles",
                columns: table => new
                {
                    ExerciseID = table.Column<int>(type: "int", nullable: false),
                    MuscleID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExerciseMuscles", x => new { x.ExerciseID, x.MuscleID });
                    table.ForeignKey(
                        name: "FK_ExerciseMuscles_Exercises_ExerciseID",
                        column: x => x.ExerciseID,
                        principalTable: "Exercises",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExerciseMuscles_MuscleGroups_MuscleID",
                        column: x => x.MuscleID,
                        principalTable: "MuscleGroups",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExerciseGroupExercises",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExerciseGroupID = table.Column<int>(type: "int", nullable: false),
                    ExerciseID = table.Column<int>(type: "int", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    Sets = table.Column<int>(type: "int", nullable: true),
                    Reps = table.Column<int>(type: "int", nullable: true),
                    RestTime = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExerciseGroupExercises", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExerciseGroupExercises_ExerciseGroups_ExerciseGroupID",
                        column: x => x.ExerciseGroupID,
                        principalTable: "ExerciseGroups",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExerciseGroupExercises_Exercises_ExerciseID",
                        column: x => x.ExerciseID,
                        principalTable: "Exercises",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccountExercises",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountID = table.Column<int>(type: "int", nullable: false),
                    ExerciseGroupID = table.Column<int>(type: "int", nullable: false),
                    AccountID1 = table.Column<int>(type: "int", nullable: true),
                    ExerciseID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountExercises", x => x.ID);
                    table.ForeignKey(
                        name: "FK_AccountExercises_Accounts_AccountID",
                        column: x => x.AccountID,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccountExercises_Accounts_AccountID1",
                        column: x => x.AccountID1,
                        principalTable: "Accounts",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_AccountExercises_ExerciseGroups_ExerciseGroupID",
                        column: x => x.ExerciseGroupID,
                        principalTable: "ExerciseGroups",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccountExercises_Exercises_ExerciseID",
                        column: x => x.ExerciseID,
                        principalTable: "Exercises",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "AccountMap",
                columns: table => new
                {
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    LocationMapId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountMap", x => new { x.AccountId, x.LocationMapId });
                    table.ForeignKey(
                        name: "FK_AccountMap_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccountMap_LocationMaps_LocationMapId",
                        column: x => x.LocationMapId,
                        principalTable: "LocationMaps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccountVipSubscriptions",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountID = table.Column<int>(type: "int", nullable: false),
                    PackageID = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OrderCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusPayment = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountVipSubscriptions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_AccountVipSubscriptions_Accounts_AccountID",
                        column: x => x.AccountID,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccountVipSubscriptions_VipPackages_PackageID",
                        column: x => x.PackageID,
                        principalTable: "VipPackages",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Blogs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Caption = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Video = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AccountID = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blogs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Blogs_Accounts_AccountID",
                        column: x => x.AccountID,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BookingPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    TrainerTimeSlotId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OrderCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusPayment = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingPayments_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Conversations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    TrainerId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conversations_Accounts_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conversations_Accounts_TrainerId",
                        column: x => x.TrainerId,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountID = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ReportType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsResolved = table.Column<bool>(type: "bit", nullable: false),
                    CreateAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reports_Accounts_AccountID",
                        column: x => x.AccountID,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShopPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrderCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusPayment = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShopPayments_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrainersPT",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    AccountID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Experience = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CategoryPT = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Workplace = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Height = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainersPT", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TrainersPT_Accounts_AccountID",
                        column: x => x.AccountID,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    AccountID = table.Column<int>(type: "int", nullable: false),
                    TransactionType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Transactions_Accounts_AccountID",
                        column: x => x.AccountID,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Wallets",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    AccountID = table.Column<int>(type: "int", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wallets", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Wallets_Accounts_AccountID",
                        column: x => x.AccountID,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    ShopId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Carts_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Carts_Shops_ShopId",
                        column: x => x.ShopId,
                        principalTable: "Shops",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExerciseGroupDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExerciseGroupExercisesId = table.Column<int>(type: "int", nullable: false),
                    AccountExerciseId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Set = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExerciseGroupDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExerciseGroupDetails_AccountExercises_AccountExerciseId",
                        column: x => x.AccountExerciseId,
                        principalTable: "AccountExercises",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExerciseGroupDetails_ExerciseGroupExercises_ExerciseGroupExercisesId",
                        column: x => x.ExerciseGroupExercisesId,
                        principalTable: "ExerciseGroupExercises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BlogComments",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BlogID = table.Column<int>(type: "int", nullable: false),
                    AccountID = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogComments", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BlogComments_Accounts_AccountID",
                        column: x => x.AccountID,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BlogComments_Blogs_BlogID",
                        column: x => x.BlogID,
                        principalTable: "Blogs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConversationId = table.Column<int>(type: "int", nullable: false),
                    SenderId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Accounts_SenderId",
                        column: x => x.SenderId,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Messages_Conversations_ConversationId",
                        column: x => x.ConversationId,
                        principalTable: "Conversations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ratings",
                columns: table => new
                {
                    RatingID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainerPTID = table.Column<int>(type: "int", nullable: false),
                    CustomerAccountID = table.Column<int>(type: "int", nullable: false),
                    StarRating = table.Column<int>(type: "int", nullable: false),
                    RatingDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.RatingID);
                    table.ForeignKey(
                        name: "FK_Ratings_Accounts_CustomerAccountID",
                        column: x => x.CustomerAccountID,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ratings_TrainersPT_TrainerPTID",
                        column: x => x.TrainerPTID,
                        principalTable: "TrainersPT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrainerDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    TrainerId = table.Column<int>(type: "int", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Achievements = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainerDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainerDetails_TrainersPT_TrainerId",
                        column: x => x.TrainerId,
                        principalTable: "TrainersPT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrainerHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainerId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OldData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NewData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChangeDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AccountId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainerHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainerHistory_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrainerHistory_TrainersPT_TrainerId",
                        column: x => x.TrainerId,
                        principalTable: "TrainersPT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrainerTimeSlots",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrainerID = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainerTimeSlots", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TrainerTimeSlots_TrainersPT_TrainerID",
                        column: x => x.TrainerID,
                        principalTable: "TrainersPT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrainerBookings",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountID = table.Column<int>(type: "int", nullable: false),
                    TrainerID = table.Column<int>(type: "int", nullable: false),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    TimeSlotID = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainerBookings", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TrainerBookings_Accounts_AccountID",
                        column: x => x.AccountID,
                        principalTable: "Accounts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrainerBookings_TrainerTimeSlots_TimeSlotID",
                        column: x => x.TimeSlotID,
                        principalTable: "TrainerTimeSlots",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_TrainerBookings_TrainersPT_TrainerID",
                        column: x => x.TrainerID,
                        principalTable: "TrainersPT",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ExerciseCategories",
                columns: new[] { "ID", "Description", "Image", "Name" },
                values: new object[,]
                {
                    { 1, "Exercises focused on cardiovascular health", "image_link_1.jpg", "Cardio" },
                    { 2, "Strength training exercises to build muscle", "image_link_2.jpg", "Strength" },
                    { 3, "Exercises focused on flexibility and mindfulness", "image_link_3.jpg", "Yoga" },
                    { 4, "Exercises to improve joint mobility and flexibility", "image_link_4.jpg", "Flexibility" },
                    { 5, "High-Intensity Interval Training for quick workouts", "image_link_5.jpg", "HIIT" }
                });

            migrationBuilder.InsertData(
                table: "LocationMaps",
                columns: new[] { "Id", "City", "CreateAt", "Link", "RecommendLocation", "Status" },
                values: new object[,]
                {
                    { 1, "Can Tho", new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d833.5521130642672!2d105.75731334847116!3d10.013177663515506!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a0897dae6803f9%3A0x714a9d4f498266ca!2sThe%20New%20Gym!5e1!3m2!1svi!2s!4v1751459259786!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "The New Gym", "Active" },
                    { 2, "Can Tho", new DateTime(2025, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d888.8943619620588!2d105.76222376953413!3d10.013464420056769!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a089a6bff50281%3A0x5c1fe477c07fbf41!2sDK%20FITNESS%20CLUB!5e1!3m2!1svi!2s!4v1751459361079!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "DK FITNESS CLUB", "Active" },
                    { 3, "Ha Noi", new DateTime(2025, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d2089850.3336248603!2d104.23370227793178!3d21.05208744378445!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ab98368671b1%3A0x3ff3d5b0f8fe9d44!2sHeros%20Fitness%20%26%20Yoga!5e1!3m2!1svi!2s!4v1751564218108!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Heros Fitness & Yoga", "Active" },
                    { 4, "Can Tho", new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3555.4597022395083!2d105.7744709!3d10.0242046!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a08825b0a1071b%3A0x9a24d20e222e8a79!2zQ2FsaWZvcm5pYSBGaXRuZXNzICYgWW9nYSBWaW5jb20gWHXDom4gS2jDoW5oIEPhuqduIFRoxqE!5e1!3m2!1svi!2s!4v1751459428793!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "California Fitness & Yoga Vincom", "Active" },
                    { 5, "TP.HCM", new DateTime(2025, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62708.992781579786!2d106.65179807910154!3d10.78739500000002!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31752ff6ebd83439%3A0xac8aeb621fdb52c8!2sThe%20New%20Gym!5e0!3m2!1svi!2s!4v1751556195375!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "The New Gym", "Active" },
                    { 6, "TP.HCM", new DateTime(2025, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62708.87103653469!2d106.68221164999997!3d10.787978800000007!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x317528acd094c2e5%3A0x271278bdf6e6bcb7!2sStar%20Fitness%20Bitexco%20HCM!5e0!3m2!1svi!2s!4v1751556383463!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Star Fitness Bitexco HCM", "Active" },
                    { 7, "Ha Noi", new DateTime(2025, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29790.30578381514!2d105.77407121658324!3d21.0411580973094!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ab4116115555%3A0xc21a0153bf103a58!2zTXZwIEZpdG5lc3MgQ-G6p3UgR2nhuqV5!5e0!3m2!1svi!2s!4v1751555538878!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Mvp Fitness Cau Giay", "Active" },
                    { 8, "Da Nang", new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61348.292901097324!2d108.21229084999999!3d16.051560849999998!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3142182b3838ff3f%3A0xce2d8f72746ffe2!2sHD%20Fitness%20Center%20-%20Ng%C3%B4%20Quy%E1%BB%81n!5e0!3m2!1svi!2s!4v1751556993486!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "HD Fitness Center - Ngo Quyen", "Active" },
                    { 9, "TP.HCM", new DateTime(2025, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62710.134194714235!2d106.63847777910159!3d10.781920099999999!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31752fc4051d475b%3A0xe516f404270ceaf3!2sFIT%20CENTER!5e0!3m2!1svi!2s!4v1751556436371!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "FIT CENTER", "Active" },
                    { 10, "Da Nang", new DateTime(2025, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61348.292901097324!2d108.21229084999999!3d16.051560849999998!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31421923b93d02fd%3A0x727cb9e9bd616970!2sONUS%20Private%20Fitness!5e0!3m2!1svi!2s!4v1751557047944!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "ONUS Private Fitness", "Active" },
                    { 11, "TP.HCM", new DateTime(2025, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62717.89878943063!2d106.59600097910159!3d10.744603300000007!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31752fceb506c041%3A0xecb6873cf77b02fb!2sPro%20Gym%20HCM!5e0!3m2!1svi!2s!4v1751556502984!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Pro Gym HCM", "Active" },
                    { 12, "TP.HCM", new DateTime(2025, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62708.87103653469!2d106.68221164999997!3d10.787978800000007!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31752f2fedc54bf9%3A0x2e7b7ebd766239f8!2sGym%20One!5e0!3m2!1svi!2s!4v1751556544748!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Gym One", "Active" },
                    { 13, "TP.HCM", new DateTime(2025, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d62713.27979131198!2d106.63666827910156!3d10.766817700000011!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31752fe9d008e3d7%3A0x9e39c229d51e1fd7!2zRklUIENFTlRFUiBTxrAgVuG6oW4gSOG6oW5o!5e0!3m2!1svi!2s!4v1751556883101!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "FIT CENTER Su Van Hanh", "Active" },
                    { 14, "Da Nang", new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61348.292901097324!2d108.21229084999999!3d16.051560849999998!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314219f28abcabc3%3A0xfdb6fbbf0e2f31fa!2sPIG%20GYM!5e0!3m2!1svi!2s!4v1751557122213!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "PIG GYM", "Active" },
                    { 15, "Can Tho", new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d31429.198383639883!2d105.75011503955079!3d10.045729600000005!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a0899f0ceae017%3A0xf6f410184783d096!2zR1lNIEFuaCBUaMO0bmcgLSAzMzUgTmd1eeG7hW4gVsSDbiBD4bur!5e0!3m2!1svi!2s!4v1751558086808!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "GYM Anh Thong - 335 Nguyen Van Cu", "Active" },
                    { 16, "Da Nang", new DateTime(2025, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61348.292901097324!2d108.21229084999999!3d16.051560849999998!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314219d01bc84751%3A0xa873e78857d52edc!2s43%20Fitness%20and%20Yoga!5e0!3m2!1svi!2s!4v1751557209352!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "43 Fitness and Yoga", "Active" },
                    { 17, "Da Nang", new DateTime(2025, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61349.30924644612!2d108.19426640541982!3d16.048261445483412!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314219b5e84c6961%3A0xdb1c721c2636d055!2zQ2FsaWZvcm5pYSBGaXRuZXNzICYgWW9nYSDEkMOgIE7hurVuZw!5e0!3m2!1svi!2s!4v1751557284872!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "California Fitness & Yoga Da Nang", "Active" },
                    { 18, "Ha Noi", new DateTime(2025, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29790.30578381514!2d105.77407121658324!3d21.0411580973094!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ab625ec7bf6f%3A0x890b27df920a1e28!2sHPC%20Gym%20Studio!5e0!3m2!1svi!2s!4v1751555662893!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "HPC Gym Studio", "Active" },
                    { 19, "Ha Noi", new DateTime(2025, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29791.52336636032!2d105.78557252883913!3d21.035069785061115!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ab4959f43995%3A0xa8ef3645edba0953!2sLevel%20Fitness%20-%20Trang%20An%20Complex!5e0!3m2!1svi!2s!4v1751555748278!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Level Fitness - Trang An Complex", "Active" },
                    { 20, "Can Tho", new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d31430.631009257086!2d105.77196199999996!3d10.030976050000001!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a0635bed863cbd%3A0x32bcded46e5c1b88!2zSEsgUGlsYXRlcyBD4bqnbiBUaMahIC0gQ04gTmd1eeG7hW4gVHLDo2k!5e0!3m2!1svi!2s!4v1751558128344!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "HK Pilates Can Tho - CN Nguyen Trai", "Active" },
                    { 21, "Ha Noi", new DateTime(2025, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29791.52336636032!2d105.78557252883913!3d21.035069785061115!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135ab07aaddec5f%3A0x328dbc6b94aab456!2sMVP%20FITNESS%20Hongkong%20Tower%20-%2001%20C%E1%BA%A7u%20Gi%E1%BA%A5y!5e0!3m2!1svi!2s!4v1751555902752!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "MVP FITNESS Hongkong Tower - 01 Cau Giay", "Active" },
                    { 22, "Ha Noi", new DateTime(2025, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29791.52336636032!2d105.78557252883913!3d21.035069785061115!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3135abe5dbe97cb1%3A0x8df57e5980a5def4!2sHome%20Fitness%20%26%20Yoga!5e0!3m2!1svi!2s!4v1751556095450!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Home Fitness & Yoga", "Active" },
                    { 23, "Da Nang", new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d61349.51249312336!2d108.18396672280265!3d16.047601558021142!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31421bba1c3c68e5%3A0x6f891360b38a035a!2zUGjDsm5nIEd5bSDEkMOgIE7hurVuZyAtIEtmaXRuZXNzIENlbnRlcg!5e0!3m2!1svi!2s!4v1751557400485!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Gym Da Nang - Kfitness Center", "Active" },
                    { 24, "Hai Phong", new DateTime(2025, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29830.206298890418!2d106.6938629!3d20.840758549999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7b5debfb5ae1%3A0xfe83cb81a90eb8cc!2sStrongFit%20Private%20Fitness%20-%20C%C6%A1%20s%E1%BB%9F%201!5e0!3m2!1svi!2s!4v1751557581061!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "StrongFit Private Fitness - Campus 1", "Active" },
                    { 25, "Hai Phong", new DateTime(2025, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29830.206298890418!2d106.6938629!3d20.840758549999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7b6cab33a365%3A0x1dced765b2ef289!2sPandora%20Fitness%20%26%20Yoga%20Center%20-%2020%20L%C3%AA%20H%E1%BB%93ng%20Phong!5e0!3m2!1svi!2s!4v1751557648415!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Pandora Fitness & Yoga Center - 20 Le Hong Phong", "Active" },
                    { 26, "Hai Phong", new DateTime(2025, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "X<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29830.206298890418!2d106.6938629!3d20.840758549999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7b6cab33a365%3A0x1dced765b2ef289!2sPandora%20Fitness%20%26%20Yoga%20Center%20-%2020%20L%C3%AA%20H%E1%BB%93ng%20Phong!5e0!3m2!1svi!2s!4v1751557648415!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "123 GYM Fitness & Yoga - 97 Bach Dang", "Active" },
                    { 27, "Hai Phong", new DateTime(2025, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29830.206298890418!2d106.69386289999997!3d20.840758549999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7b96cd8af839%3A0x1f29bc0f4301db9c!2sHyperCamp%20Fitness%20-%20Gym%20%26%20Yoga!5e0!3m2!1svi!2s!4v1751557854567!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "HyperCamp Fitness - Gym & Yoga", "Active" },
                    { 28, "Hai Phong", new DateTime(2025, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29826.110241881463!2d106.66234953955076!3d20.861415599999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7af449b86ce9%3A0xb55dddef62fc7039!2sPassio%20Fitness%20%26%20Yoga%20Center!5e0!3m2!1svi!2s!4v1751557901663!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Passio Fitness & Yoga Center", "Active" },
                    { 29, "Hai Phong", new DateTime(2025, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d29830.206298890418!2d106.69386290000003!3d20.840758549999997!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x314a7bd792282ce5%3A0xf08e4c99c31876ad!2sPT.Private%20Gym!5e0!3m2!1svi!2s!4v1751557966915!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "PT.Private Gym", "Active" },
                    { 30, "Can Tho", new DateTime(2025, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d31429.702531637697!2d105.75061413955075!3d10.040540200000004!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x31a08810ef634325%3A0xc1d0b64cb2811682!2sPerfect%20Gym!5e0!3m2!1svi!2s!4v1751558239286!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Perfect Gym", "Active" },
                    { 31, "Vinh Long", new DateTime(2025, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d31960.788500246188!2d105.94340922540154!3d10.252171502131237!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x310a9d2e0b2e189d%3A0xf2432824b42cc8af!2sSolo%20GYM!5e1!3m2!1svi!2s!4v1751565019569!5m2!1svi!2s\" width=\"600\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\" referrerpolicy=\"no-referrer-when-downgrade\"></iframe>", "Solo GYM", "Active" }
                });

            migrationBuilder.InsertData(
                table: "MuscleGroups",
                columns: new[] { "ID", "Description", "Image", "Name" },
                values: new object[,]
                {
                    { 1, "Muscle group focusing on chest area", "/img/chest_image.jpg", "Chest" },
                    { 2, "Muscle group focusing on leg muscles", "/img/legs_image.jpg", "Legs" },
                    { 3, "Muscle group focusing on back muscles", "/img/back_image.jpg", "Back" },
                    { 4, "Muscle group focusing on shoulder area", "/img/shoulders_image.jpg", "Shoulders" },
                    { 5, "Muscle group focusing on biceps and triceps", "/img/arms_image.jpg", "Arms" },
                    { 6, "Muscle group focusing on abdominal muscles", "/img/abs_image.jpg", "Abs" },
                    { 7, "Muscle group focusing on gluteal muscles", "/img/glutes_image.jpg", "Glutes" },
                    { 8, "Muscle group focusing on calf muscles", "/img/calves_image.jpg", "Calves" },
                    { 9, "Muscle group focusing on forearm muscles", "/img/forearms_image.jpg", "Forearms" },
                    { 10, "Muscle group focusing on side abdominal muscles", "/img/obliques_image.jpg", "Obliques" },
                    { 11, "Muscle group focusing on trapezius muscles", "/img/traps_image.jpg", "Traps" },
                    { 12, "Muscle group focusing on latissimus dorsi muscles", "/img/lats_image.jpg", "Lats" },
                    { 13, "Muscle group focusing on rear thigh muscles", "/img/hamstrings_image.jpg", "Hamstrings" }
                });

            migrationBuilder.InsertData(
                table: "NutritionGroups",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { "NG1", "Foods primarily derived from plant sources, rich in vitamins and minerals.", "Vegetables" },
                    { "NG2", "Sweet and fleshy products of plants, often high in fiber and antioxidants.", "Fruits" },
                    { "NG3", "Foods high in protein, essential for muscle growth and repair.", "Proteins" },
                    { "NG4", "Carbohydrate-rich foods derived from cereal crops.", "Grains" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "ID", "Name" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Customer" },
                    { 3, "Trainer" },
                    { 4, "High Admin" }
                });

            migrationBuilder.InsertData(
                table: "ShopCategories",
                columns: new[] { "Id", "Description", "Name", "Status" },
                values: new object[,]
                {
                    { 1, "Category for electronic devices and gadgets", "Electronics", "Active" },
                    { 2, "Category for apparel and accessories", "Clothing", "Active" },
                    { 3, "Category for sports equipment and gear", "Sports", "Active" },
                    { 4, "Protein powders, vitamins, and other gym supplements", "Supplements", "Active" },
                    { 5, "Equipment and tools for gym training", "Gym Equipment", "Active" },
                    { 6, "Clothing for workout and training", "Activewear", "Active" },
                    { 7, "Fitness accessories like gloves, bottles, etc.", "Accessories", "Active" },
                    { 8, "Healthy food and meal prep products", "Nutrition", "Active" }
                });

            migrationBuilder.InsertData(
                table: "VipPackages",
                columns: new[] { "ID", "CreateAt", "Description", "DurationDays", "Name", "Price" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Basic VIP Package with limited accesssssssss", 30, "Basic", 10000m },
                    { 2, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Premium VIP Package with extended features", 60, "Premium", 20000m },
                    { 3, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pro VIP Package with full access and priority support", 90, "Pro", 50000m }
                });

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "ID", "Address", "Birthday", "CCCD", "CreateAt", "Fullname", "Gender", "Img", "Mail", "Password", "Phone", "RefreshToken", "RefreshTokenExpiryTime", "RoleID", "Status", "TokenVersion", "UpdateAt" },
                values: new object[,]
                {
                    { 1, "Quoi An, Vung Liem, Vinh Long", new DateTime(2003, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "086203003931", new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Truong Tran Long", "Male", null, "truongtranlong23@gmail.com", "72111758bb4899eabb940e2f71f04539", "0868984121", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Active", 0, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Hem 147, CMT8, Can Tho", new DateTime(2004, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "987654321", new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tran Huynh Thanh Truc", "Female", null, "tructhtce182088@fpt.edu.vn", "72111758bb4899eabb940e2f71f04539", "0949050904", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Active", 0, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "789 Phan Xich Long, HCM", new DateTime(1988, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "112233445", new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Le Nhat Truong", "Male", null, "truonglee2605@gmail.com", "72111758bb4899eabb940e2f71f04539", "0923456789", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Active", 0, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "789 Phan Xich Long, HCM", new DateTime(1988, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "142584958475", new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nguyen Huynh The Phong", "Male", null, "phongbigguy23@gmail.com", "72111758bb4899eabb940e2f71f04539", "0999999999", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Active", 0, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "ExerciseGroups",
                columns: new[] { "ID", "CategoryID", "CreatedAt", "Description", "DifficultyLevel", "Duration", "Image", "MuscleGroupID", "Name", "Status", "UpdatedAt", "VipOnly" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "A full-body workout group designed to enhance muscle strength and improve endurance.", 2, 45, "/img/full_body_strength.jpg", null, "Full Body Strength", true, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 2, 2, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "A workout group focused on abs and lower back to build a strong core.", 3, 30, "/img/core_burner.jpg", null, "Core Burner", true, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 3, 1, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "High-intensity cardio workout group to burn calories and boost cardiovascular health.", 1, 20, "/img/cardio_blast.jpg", null, "Cardio Blast", true, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 4, 3, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "A calming yoga workout group to improve flexibility and mindfulness.", 1, 40, "/img/yoga_flow.jpg", null, "Yoga Flow", true, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 5, 4, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "A gentle workout group to enhance joint mobility and flexibility.", 1, 25, "/img/flexibility_stretch.jpg", null, "Flexibility Stretch", true, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), false },
                    { 6, 5, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "A high-intensity interval training group for quick and effective workouts.", 3, 20, "/img/hiit_challenge.jpg", null, "HIIT Challenge", true, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), true }
                });

            migrationBuilder.InsertData(
                table: "Exercises",
                columns: new[] { "ID", "CategoryID", "Description", "Difficulty_level", "Name", "Status", "Video" },
                values: new object[,]
                {
                    { 1, 1, "A light cardio exercise for stamina", "Easy", "Jogging", "Active", "/img/jogging_video.mp4" },
                    { 2, 1, "A cardio workout for lower body strength", "Medium", "Cycling", "Active", "/img/cycling_video.mp4" },
                    { 3, 1, "A high-energy cardio exercise", "Medium", "Jump Rope", "Active", "/img/jump_rope_video.mp4" },
                    { 4, 1, "A full-body cardio workout", "Medium", "Swimming", "Active", "/img/swimming_video.mp4" },
                    { 5, 1, "A low-impact cardio exercise", "Easy", "Brisk Walking", "Active", "/img/brisk_walking_video.mp4" },
                    { 6, 2, "A strength exercise for lower body", "Medium", "Squats", "Active", "/img/squats_video.mp4" },
                    { 7, 2, "A chest strength training exercise", "Hard", "Bench Press", "Active", "/img/bench_press_video.mp4" },
                    { 8, 2, "A full-body strength exercise", "Hard", "Deadlifts", "Active", "/img/deadlifts_video.mp4" },
                    { 9, 2, "An upper body strength exercise", "Hard", "Pull-ups", "Active", "/img/pull_ups_video.mp4" },
                    { 10, 2, "A leg strength training exercise", "Medium", "Lunges", "Active", "/img/lunges_video.mp4" },
                    { 11, 3, "A yoga pose for balance and focus", "Easy", "Tree Pose", "Active", "/img/tree_pose_video.mp4" },
                    { 12, 3, "A yoga pose to strengthen legs", "Medium", "Warrior II", "Active", "/img/warrior_ii_video.mp4" },
                    { 13, 3, "A yoga flow for spine flexibility", "Easy", "Cat-Cow Pose", "Active", "/img/cat_cow_video.mp4" },
                    { 14, 3, "A resting yoga pose for relaxation", "Easy", "Child's Pose", "Active", "/img/childs_pose_video.mp4" },
                    { 15, 3, "A yoga pose for back strength", "Medium", "Bridge Pose", "Active", "/img/bridge_pose_video.mp4" },
                    { 16, 4, "A stretch to improve leg flexibility", "Easy", "Hamstring Stretch", "Active", "/img/hamstring_stretch_video.mp4" },
                    { 17, 4, "A stretch for upper body flexibility", "Easy", "Shoulder Stretch", "Active", "/img/shoulder_stretch_video.mp4" },
                    { 18, 5, "A high-intensity full-body exercise", "Hard", "Burpees", "Active", "/img/burpees_video.mp4" },
                    { 19, 5, "A fast-paced HIIT cardio exercise", "Hard", "Mountain Climbers", "Active", "/img/mountain_climbers_video.mp4" }
                });

            migrationBuilder.InsertData(
                table: "Foods",
                columns: new[] { "Id", "Calories", "Carbs", "Description", "Fat", "ImageUrl", "Name", "NutritionGroupId", "Protein" },
                values: new object[,]
                {
                    { 1, 55.0, 11.199999999999999, "A green vegetable rich in fiber, vitamins C, K, and folate.", 0.59999999999999998, "https://example.com/images/broccoli.jpg", "Broccoli", "NG1", 3.7000000000000002 },
                    { 2, 95.0, 25.100000000000001, "A sweet, crisp fruit high in fiber and vitamin C.", 0.29999999999999999, "https://example.com/images/apple.jpg", "Apple", "NG2", 0.5 },
                    { 3, 165.0, 0.0, "Lean meat high in protein and low in fat.", 3.6000000000000001, "https://example.com/images/chicken_breast.jpg", "Chicken Breast", "NG3", 31.0 },
                    { 4, 215.0, 45.0, "A whole grain rich in fiber and nutrients.", 1.6000000000000001, "https://example.com/images/brown_rice.jpg", "Brown Rice", "NG4", 5.0 }
                });

            migrationBuilder.InsertData(
                table: "Shops",
                columns: new[] { "Id", "CategoryId", "Description", "Dimensions", "Image", "Name", "Price", "Quantity", "Status", "Weight" },
                values: new object[,]
                {
                    { 1, 1, "High-performance laptop for professionals", "38x25x2.5 cm", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-10.jpg", "Black blouse", 10000, 15, "Active", "2.5kg" },
                    { 2, 2, "Breathable t-shirt for workouts", "50x70 cm", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-7.jpg", "Black Sweatshirt", 11000, 50, "Active", "0.2kg" },
                    { 3, 3, "Versatile dumbbell set for strength training", "30x15x10 cm", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-4.jpg", "Gray Sweatshirt", 12000, 20, "Active", "10kg" },
                    { 4, 4, "High-quality whey protein for muscle gain", "20x30x10 cm", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-10.jpg", "Whey Protein", 13000, 30, "Active", "1kg" },
                    { 5, 5, "Compact and versatile dumbbells for home workouts", "40x20x20 cm", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-4.jpg", "Adjustable Dumbbell Set", 14000, 15, "Active", "20kg" },
                    { 6, 6, "Breathable and stretchable t-shirt for training", "40x30x1 cm", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-7.jpg", "Men's Compression T-Shirt", 15000, 50, "Active", "0.3kg" },
                    { 7, 7, "Comfortable gloves to protect your hands during workouts", "15x10x2 cm", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-6.jpg", "Lifting Gloves", 16000, 80, "Active", "0.2kg" },
                    { 8, 8, "Reusable containers for healthy meal planning", "30x25x10 cm", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/shop-image-5.jpg", "Meal Prep Containers Set", 17000, 40, "Active", "1kg" }
                });

            migrationBuilder.InsertData(
                table: "AccountMap",
                columns: new[] { "AccountId", "LocationMapId" },
                values: new object[,]
                {
                    { 1, 31 },
                    { 2, 30 },
                    { 3, 22 }
                });

            migrationBuilder.InsertData(
                table: "AccountVipSubscriptions",
                columns: new[] { "ID", "AccountID", "Description", "EndDate", "OrderCode", "PackageID", "Price", "StartDate", "Status", "StatusPayment" },
                values: new object[,]
                {
                    { 1, 2, "1 month", new DateTime(2025, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "784934", 1, 10000m, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", "PAID" },
                    { 2, 3, "2 month", new DateTime(2025, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "543754", 2, 20000m, new DateTime(2025, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Inactive", "PAID" },
                    { 3, 4, "2 month", new DateTime(2025, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "421575", 2, 20000m, new DateTime(2025, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", "PAID" },
                    { 4, 3, "2 month", new DateTime(2025, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "523132", 1, 10000m, new DateTime(2025, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Inactive", "PAID" }
                });

            migrationBuilder.InsertData(
                table: "Blogs",
                columns: new[] { "ID", "AccountID", "Caption", "CreateDate", "Description", "Image", "Status", "Video" },
                values: new object[,]
                {
                    { 1, 3, "Fitness Tips for Beginners", new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "There wasn't a whole lot he ", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/blog-post-img-1.jpg", "Active", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/blog-post-img-1.jpg" },
                    { 2, 2, "Top Yoga Poses for Flexibility", new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "The clowns had taken over. And yes, they were literally clowns. Over 100 had appeared out of a small VW bug that had been driven up to the bank. Now they were all inside and had taken it over.", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/blog-post-img-3.jpg", "Active", "https://prowess.qodeinteractive.com/wp-content/uploads/2018/02/blog-post-img-3.jpg" },
                    { 3, 2, "Healthy Eating for Muscle Gain", new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "The clowns had taken over. And yes, they were literally clowns.", "https://static.wixstatic.com/media/11062b_66083561ce8c4eee8eb75442e0ee0e60~mv2_d_5000_3333_s_4_2.jpg/v1/fit/w_2500,h_1330,al_c/11062b_66083561ce8c4eee8eb75442e0ee0e60~mv2_d_5000_3333_s_4_2.jpg", "Active", "https://static.wixstatic.com/media/11062b_66083561ce8c4eee8eb75442e0ee0e60~mv2_d_5000_3333_s_4_2.jpg/v1/fit/w_2500,h_1330,al_c/11062b_66083561ce8c4eee8eb75442e0ee0e60~mv2_d_5000_3333_s_4_2.jpg" }
                });

            migrationBuilder.InsertData(
                table: "BookingPayments",
                columns: new[] { "Id", "AccountId", "Description", "Name", "OrderCode", "Price", "StartDate", "Status", "StatusPayment", "TrainerTimeSlotId" },
                values: new object[,]
                {
                    { 1, 1, "1", "Black blouse", "436575", 10000m, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", "PAID", 1 },
                    { 2, 2, "1", "Black Sweatshirt", "523574", 11000m, new DateTime(2025, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", "PAID", 2 }
                });

            migrationBuilder.InsertData(
                table: "Conversations",
                columns: new[] { "Id", "CreatedAt", "CustomerId", "TrainerId" },
                values: new object[] { 1, new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 3 });

            migrationBuilder.InsertData(
                table: "ExerciseDetails",
                columns: new[] { "ID", "Description", "ExerciseID", "img" },
                values: new object[,]
                {
                    { 1, "Warm up with a 5-minute slow walk to prepare your muscles.", 1, null },
                    { 2, "Begin jogging at a steady pace, keeping your posture upright.", 1, null },
                    { 3, "Maintain even breathing and continue for the desired duration.", 1, null },
                    { 4, "Adjust your bike seat to a comfortable height.", 2, null },
                    { 5, "Start pedaling at a moderate pace, keeping your knees soft.", 2, null },
                    { 6, "Increase speed gradually and maintain for 10-15 minutes.", 2, null },
                    { 7, "Hold the rope handles with both hands, standing with feet together.", 3, null },
                    { 8, "Swing the rope over your head and jump as it passes under your feet.", 3, null },
                    { 9, "Continue jumping at a steady rhythm for 1-2 minutes.", 3, null },
                    { 10, "Enter the water and adjust to the temperature.", 4, null },
                    { 11, "Start with a freestyle stroke, keeping your body streamlined.", 4, null },
                    { 12, "Swim laps at a steady pace for 10-20 minutes.", 4, null },
                    { 13, "Warm up with a slow walk for 3-5 minutes.", 5, null },
                    { 14, "Walk briskly, swinging your arms naturally.", 5, null },
                    { 15, "Maintain the pace for 20-30 minutes, focusing on breathing.", 5, null },
                    { 16, "Stand with feet shoulder-width apart, toes slightly outward.", 6, null },
                    { 17, "Lower your hips as if sitting back into a chair, keeping knees over toes.", 6, null },
                    { 18, "Push back up to the starting position, engaging your glutes.", 6, null },
                    { 19, "Lie on a bench with a barbell above your chest.", 7, null },
                    { 20, "Grip the bar slightly wider than shoulder-width and lower it to your chest.", 7, null },
                    { 21, "Push the bar back up until your arms are fully extended.", 7, null },
                    { 22, "Stand with feet hip-width apart, barbell over mid-foot.", 8, null },
                    { 23, "Bend at the hips and knees, gripping the bar with both hands.", 8, null },
                    { 24, "Lift the bar by straightening your hips and knees, keeping back straight.", 8, null },
                    { 25, "Hang from a bar with palms facing away, hands shoulder-width apart.", 9, null },
                    { 26, "Pull your body up until your chin is above the bar.", 9, null },
                    { 27, "Lower yourself back down with control to the starting position.", 9, null },
                    { 28, "Stand upright with feet hip-width apart.", 10, null },
                    { 29, "Step forward with one leg, lowering your hips until both knees are bent at 90 degrees.", 10, null },
                    { 30, "Push back to the starting position and repeat with the other leg.", 10, null },
                    { 31, "Stand tall, shifting weight onto one leg.", 11, "/img/yoga1.jpg" },
                    { 32, "Place the sole of the other foot on your inner thigh or calf.", 11, "/img/yoga2.jpg" },
                    { 33, "Hold for 30 seconds, focusing on balance and breathing.", 11, "/img/yoga3.jpg" },
                    { 34, "Step wide with one foot forward, bending the front knee.", 12, null },
                    { 35, "Extend arms parallel to the floor, gazing over the front hand.", 12, null },
                    { 36, "Hold the pose for 30-60 seconds, keeping hips open.", 12, null },
                    { 37, "Start on all fours with hands under shoulders and knees under hips.", 13, null },
                    { 38, "Arch your back downward for Cow pose, lifting your head.", 13, null },
                    { 39, "Round your back upward for Cat pose, tucking your chin, and repeat.", 13, null },
                    { 40, "Kneel on the floor, sitting back on your heels.", 14, null },
                    { 41, "Lower your torso forward, extending arms in front.", 14, null },
                    { 42, "Rest your forehead on the ground and breathe deeply for 1 minute.", 14, null },
                    { 43, "Lie on your back with knees bent and feet flat on the floor.", 15, null },
                    { 44, "Lift your hips toward the ceiling, engaging your glutes.", 15, null },
                    { 45, "Hold for 30 seconds, then lower back down slowly.", 15, null },
                    { 46, "Sit with one leg extended and the other bent.", 16, null },
                    { 47, "Reach toward your toes on the extended leg, keeping back straight.", 16, null },
                    { 48, "Hold the stretch for 20-30 seconds, then switch legs.", 16, null },
                    { 49, "Stand or sit with a straight back.", 17, null },
                    { 50, "Bring one arm across your body and hold with the opposite hand.", 17, null },
                    { 51, "Hold for 20-30 seconds, then switch arms.", 17, null },
                    { 52, "Start in a standing position with feet shoulder-width apart.", 18, null },
                    { 53, "Drop into a squat, place hands on the floor, and jump back to a plank.", 18, null },
                    { 54, "Push up, jump back to squat, then leap upward with arms raised.", 18, null },
                    { 55, "Start in a plank position with hands under shoulders.", 19, null },
                    { 56, "Quickly bring one knee toward your chest, then switch legs.", 19, null },
                    { 57, "Continue alternating legs at a fast pace for 30-60 seconds.", 19, null }
                });

            migrationBuilder.InsertData(
                table: "ExerciseGroupExercises",
                columns: new[] { "Id", "ExerciseGroupID", "ExerciseID", "Order", "Reps", "RestTime", "Sets" },
                values: new object[,]
                {
                    { 1, 1, 6, 1, 12, 60, 3 },
                    { 2, 1, 7, 2, 10, 60, 3 },
                    { 3, 1, 8, 3, 8, 90, 3 },
                    { 4, 1, 9, 4, 10, 60, 3 },
                    { 5, 1, 10, 5, 12, 60, 3 },
                    { 6, 2, 14, 1, null, 30, 3 },
                    { 7, 2, 6, 2, 15, 45, 3 },
                    { 8, 2, 18, 3, 20, 30, 3 },
                    { 9, 3, 1, 1, 30, 20, 3 },
                    { 10, 3, 2, 2, 30, 20, 3 },
                    { 11, 3, 3, 3, 30, 20, 3 },
                    { 12, 4, 11, 1, null, 30, 2 },
                    { 13, 4, 12, 2, null, 30, 2 },
                    { 14, 4, 13, 3, null, 30, 2 },
                    { 15, 5, 16, 1, null, 20, 2 },
                    { 16, 5, 17, 2, null, 20, 2 },
                    { 17, 6, 18, 1, 15, 15, 4 },
                    { 18, 6, 19, 2, 20, 15, 4 }
                });

            migrationBuilder.InsertData(
                table: "ExerciseMuscles",
                columns: new[] { "ExerciseID", "MuscleID" },
                values: new object[,]
                {
                    { 1, 2 },
                    { 2, 2 },
                    { 3, 2 },
                    { 4, 2 },
                    { 5, 2 },
                    { 6, 1 },
                    { 7, 1 },
                    { 8, 3 },
                    { 9, 5 },
                    { 10, 2 },
                    { 11, 4 },
                    { 12, 2 },
                    { 13, 3 },
                    { 14, 6 },
                    { 15, 3 },
                    { 16, 2 },
                    { 17, 4 },
                    { 18, 6 },
                    { 19, 2 }
                });

            migrationBuilder.InsertData(
                table: "Reports",
                columns: new[] { "Id", "AccountID", "Content", "CreateAt", "ImageUrl", "IsResolved", "ReportType", "Title" },
                values: new object[,]
                {
                    { 1, 2, "When I click the login button, nothing happens on Chrome.", new DateTime(2025, 7, 27, 19, 51, 19, 723, DateTimeKind.Local).AddTicks(2792), "/uploads/report1.png", false, "UI", "Login button not working" },
                    { 2, 2, "Received HTTP 500 when calling /api/user/info.", new DateTime(2025, 7, 28, 19, 51, 19, 723, DateTimeKind.Local).AddTicks(2805), null, true, "API", "API 500 error" }
                });

            migrationBuilder.InsertData(
                table: "ShopPayments",
                columns: new[] { "Id", "AccountId", "Description", "Name", "OrderCode", "Price", "StartDate", "Status", "StatusPayment" },
                values: new object[,]
                {
                    { 1, 1, "1", "Black blouse", "436575", 10000m, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", "PAID" },
                    { 2, 2, "1", "Black Sweatshirt", "523574", 11000m, new DateTime(2025, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", "PAID" },
                    { 3, 3, "2", "Whey Protein", "537684", 26000m, new DateTime(2025, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", "PAID" },
                    { 4, 1, "1", "Adjustable Dumbbell Set", "784934", 14000m, new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", "PAID" }
                });

            migrationBuilder.InsertData(
                table: "TrainersPT",
                columns: new[] { "ID", "AccountID", "AvatarUrl", "Bio", "CategoryPT", "CreateDate", "Experience", "Height", "Name", "Status", "Weight", "Workplace" },
                values: new object[,]
                {
                    { 1, 3, "/images/users/3ba5d032-7c9b-432e-8888-8ddf991e9326.jpg", "Started a career in fitness training.", "Fitness", new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "5 years of fitness training", 175.0m, "Nguyen Hoang Nam", "Active", 72.0m, "789 Phan Xich Long, HCM" },
                    { 2, 2, "/images/users/3ba5d032-7c9b-432e-8888-8ddf991e9326.jpg", "Started a career in fitness training.", "Yoga", new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "3 years of Yoga training", 175.0m, "Nguyen Hoang Nam", "Active", 72.0m, "789 Phan Xich Long, HCM" }
                });

            migrationBuilder.InsertData(
                table: "Wallets",
                columns: new[] { "ID", "AccountID", "Balance" },
                values: new object[,]
                {
                    { 1, 1, 10000000.00m },
                    { 2, 2, 10000000.00m },
                    { 3, 3, 10000000.00m }
                });

            migrationBuilder.InsertData(
                table: "BlogComments",
                columns: new[] { "ID", "AccountID", "BlogID", "Content", "CreateDate", "Status" },
                values: new object[,]
                {
                    { 1, 2, 1, "Nice", new DateTime(2025, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Visible" },
                    { 2, 3, 2, "Nice", new DateTime(2025, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Visible" }
                });

            migrationBuilder.InsertData(
                table: "Messages",
                columns: new[] { "Id", "Content", "ConversationId", "IsDeleted", "IsRead", "SenderId", "SentAt" },
                values: new object[,]
                {
                    { 1, "Chào anh Nam, em muốn hỏi về gói tập thể lực ạ!", 1, false, true, 2, new DateTime(2025, 5, 15, 9, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Chào em Trúc, gói tập đó sẽ kéo dài 6 tuần và có hỗ trợ cá nhân nhé.", 1, false, false, 3, new DateTime(2025, 5, 15, 9, 32, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Ratings",
                columns: new[] { "RatingID", "CustomerAccountID", "RatingDate", "StarRating", "TrainerPTID" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2025, 5, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 1 },
                    { 2, 1, new DateTime(2025, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2 }
                });

            migrationBuilder.InsertData(
                table: "TrainerDetails",
                columns: new[] { "Id", "Achievements", "LastUpdated", "TrainerId" },
                values: new object[,]
                {
                    { 1, "Fitness Trainer Certification 2023", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, "Second Place in National Fitness Competition 2025", new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 3, "Basic Yoga Certification 2023", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 4, "Silver Medal in International Yoga Competition 2025", new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 }
                });

            migrationBuilder.InsertData(
                table: "TrainerHistory",
                columns: new[] { "Id", "AccountId", "Action", "ChangeDate", "NewData", "OldData", "TrainerId" },
                values: new object[,]
                {
                    { 1, 3, "Update", new DateTime(2025, 5, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "{\"ID\":1,\"Name\":\"Nguyen Hoang Nam\",\"Experience\":\"6 years of fitness training\",\"CategoryPT\":\"Fitness\",\"Status\":\"Active\",\"Bio\":\"Professional fitness trainer with 6 years of experience.\",\"Height\":175.0,\"Weight\":73.0,\"Achievements\":[\"Fitness Trainer Certification 2023\",\"Second Place in National Fitness Competition 2025\"],\"AccountID\":3}", "{\"ID\":1,\"Name\":\"Nguyen Hoang Nam\",\"Experience\":\"5 years of fitness training\",\"CategoryPT\":\"Fitness\",\"Status\":\"Active\",\"Bio\":\"Started a career in fitness training.\",\"Height\":175.0,\"Weight\":72.0,\"Achievements\":[\"Fitness Trainer Certification 2023\"],\"AccountID\":3}", 1 },
                    { 2, 3, "Update", new DateTime(2025, 5, 21, 14, 0, 0, 0, DateTimeKind.Unspecified), "{\"ID\":2,\"Name\":\"Nguyen Hoang Nam\",\"Experience\":\"4 years of Yoga training\",\"CategoryPT\":\"Yoga\",\"Status\":\"Active\",\"Bio\":\"Yoga trainer with 4 years of experience.\",\"Height\":175.0,\"Weight\":72.5,\"Achievements\":[\"Basic Yoga Certification 2023\",\"Silver Medal in International Yoga Competition 2025\"],\"AccountID\":3}", "{\"ID\":2,\"Name\":\"Nguyen Hoang Nam\",\"Experience\":\"3 years of Yoga training\",\"CategoryPT\":\"Yoga\",\"Status\":\"Active\",\"Bio\":\"Started a career in fitness training.\",\"Height\":175.0,\"Weight\":72.0,\"Achievements\":[\"Basic Yoga Certification 2023\"],\"AccountID\":3}", 2 }
                });

            migrationBuilder.InsertData(
                table: "TrainerTimeSlots",
                columns: new[] { "ID", "CreatedAt", "Date", "DayOfWeek", "EndTime", "Note", "Price", "StartTime", "Status", "TrainerID", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 7, 29, 12, 51, 19, 723, DateTimeKind.Utc).AddTicks(3121), new DateTime(2025, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, new TimeSpan(0, 8, 30, 0, 0), null, 150000.00m, new TimeSpan(0, 7, 0, 0, 0), "Available", 1, null },
                    { 2, new DateTime(2025, 7, 29, 12, 51, 19, 723, DateTimeKind.Utc).AddTicks(3123), new DateTime(2025, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new TimeSpan(0, 10, 30, 0, 0), null, 150000.00m, new TimeSpan(0, 9, 0, 0, 0), "Booked", 1, null },
                    { 3, new DateTime(2025, 7, 29, 12, 51, 19, 723, DateTimeKind.Utc).AddTicks(3126), new DateTime(2025, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, new TimeSpan(0, 15, 30, 0, 0), null, 200000.00m, new TimeSpan(0, 14, 0, 0, 0), "Available", 2, null }
                });

            migrationBuilder.InsertData(
                table: "TrainerBookings",
                columns: new[] { "ID", "AccountID", "BookingDate", "CreatedAt", "DurationMinutes", "Note", "Status", "TimeSlotID", "TrainerID", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2025, 7, 21, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 7, 29, 12, 51, 19, 723, DateTimeKind.Utc).AddTicks(3145), 90, null, "Confirmed", 2, 1, null },
                    { 2, 2, new DateTime(2025, 7, 22, 16, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 7, 29, 12, 51, 19, 723, DateTimeKind.Utc).AddTicks(3147), 90, null, "Pending", 3, 1, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountExercises_AccountID_ExerciseGroupID",
                table: "AccountExercises",
                columns: new[] { "AccountID", "ExerciseGroupID" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountExercises_AccountID1",
                table: "AccountExercises",
                column: "AccountID1");

            migrationBuilder.CreateIndex(
                name: "IX_AccountExercises_ExerciseGroupID",
                table: "AccountExercises",
                column: "ExerciseGroupID");

            migrationBuilder.CreateIndex(
                name: "IX_AccountExercises_ExerciseID",
                table: "AccountExercises",
                column: "ExerciseID");

            migrationBuilder.CreateIndex(
                name: "IX_AccountMap_LocationMapId",
                table: "AccountMap",
                column: "LocationMapId");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_CCCD",
                table: "Accounts",
                column: "CCCD",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_Mail",
                table: "Accounts",
                column: "Mail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_Phone",
                table: "Accounts",
                column: "Phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_RoleID",
                table: "Accounts",
                column: "RoleID");

            migrationBuilder.CreateIndex(
                name: "IX_AccountVipSubscriptions_AccountID",
                table: "AccountVipSubscriptions",
                column: "AccountID");

            migrationBuilder.CreateIndex(
                name: "IX_AccountVipSubscriptions_PackageID",
                table: "AccountVipSubscriptions",
                column: "PackageID");

            migrationBuilder.CreateIndex(
                name: "IX_BlogComments_AccountID",
                table: "BlogComments",
                column: "AccountID");

            migrationBuilder.CreateIndex(
                name: "IX_BlogComments_BlogID",
                table: "BlogComments",
                column: "BlogID");

            migrationBuilder.CreateIndex(
                name: "IX_Blogs_AccountID",
                table: "Blogs",
                column: "AccountID");

            migrationBuilder.CreateIndex(
                name: "IX_BookingPayments_AccountId",
                table: "BookingPayments",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_AccountId",
                table: "Carts",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_ShopId",
                table: "Carts",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_CustomerId",
                table: "Conversations",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_TrainerId",
                table: "Conversations",
                column: "TrainerId");

            migrationBuilder.CreateIndex(
                name: "IX_ExerciseDetails_ExerciseID",
                table: "ExerciseDetails",
                column: "ExerciseID");

            migrationBuilder.CreateIndex(
                name: "IX_ExerciseGroupDetails_AccountExerciseId",
                table: "ExerciseGroupDetails",
                column: "AccountExerciseId");

            migrationBuilder.CreateIndex(
                name: "IX_ExerciseGroupDetails_ExerciseGroupExercisesId",
                table: "ExerciseGroupDetails",
                column: "ExerciseGroupExercisesId");

            migrationBuilder.CreateIndex(
                name: "IX_ExerciseGroupExercises_ExerciseGroupID",
                table: "ExerciseGroupExercises",
                column: "ExerciseGroupID");

            migrationBuilder.CreateIndex(
                name: "IX_ExerciseGroupExercises_ExerciseID",
                table: "ExerciseGroupExercises",
                column: "ExerciseID");

            migrationBuilder.CreateIndex(
                name: "IX_ExerciseGroups_CategoryID",
                table: "ExerciseGroups",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_ExerciseGroups_MuscleGroupID",
                table: "ExerciseGroups",
                column: "MuscleGroupID");

            migrationBuilder.CreateIndex(
                name: "IX_ExerciseMuscles_MuscleID",
                table: "ExerciseMuscles",
                column: "MuscleID");

            migrationBuilder.CreateIndex(
                name: "IX_Exercises_CategoryID",
                table: "Exercises",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Foods_NutritionGroupId",
                table: "Foods",
                column: "NutritionGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConversationId",
                table: "Messages",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderId",
                table: "Messages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_CustomerAccountID",
                table: "Ratings",
                column: "CustomerAccountID");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_TrainerPTID",
                table: "Ratings",
                column: "TrainerPTID");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_AccountID",
                table: "Reports",
                column: "AccountID");

            migrationBuilder.CreateIndex(
                name: "IX_ShopPayments_AccountId",
                table: "ShopPayments",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Shops_CategoryId",
                table: "Shops",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainerBookings_AccountID",
                table: "TrainerBookings",
                column: "AccountID");

            migrationBuilder.CreateIndex(
                name: "IX_TrainerBookings_TimeSlotID",
                table: "TrainerBookings",
                column: "TimeSlotID");

            migrationBuilder.CreateIndex(
                name: "IX_TrainerBookings_TrainerID",
                table: "TrainerBookings",
                column: "TrainerID");

            migrationBuilder.CreateIndex(
                name: "IX_TrainerDetails_TrainerId",
                table: "TrainerDetails",
                column: "TrainerId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainerHistory_AccountId",
                table: "TrainerHistory",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainerHistory_TrainerId",
                table: "TrainerHistory",
                column: "TrainerId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainersPT_AccountID",
                table: "TrainersPT",
                column: "AccountID");

            migrationBuilder.CreateIndex(
                name: "IX_TrainerTimeSlots_TrainerID",
                table: "TrainerTimeSlots",
                column: "TrainerID");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_AccountID",
                table: "Transactions",
                column: "AccountID");

            migrationBuilder.CreateIndex(
                name: "IX_Wallets_AccountID",
                table: "Wallets",
                column: "AccountID",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccountMap");

            migrationBuilder.DropTable(
                name: "AccountVipSubscriptions");

            migrationBuilder.DropTable(
                name: "BlogComments");

            migrationBuilder.DropTable(
                name: "BookingPayments");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "ExerciseDetails");

            migrationBuilder.DropTable(
                name: "ExerciseGroupDetails");

            migrationBuilder.DropTable(
                name: "ExerciseMuscles");

            migrationBuilder.DropTable(
                name: "Foods");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Ratings");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "ScheduleEntries");

            migrationBuilder.DropTable(
                name: "ShopPayments");

            migrationBuilder.DropTable(
                name: "TrainerBookings");

            migrationBuilder.DropTable(
                name: "TrainerDetails");

            migrationBuilder.DropTable(
                name: "TrainerHistory");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "Wallets");

            migrationBuilder.DropTable(
                name: "LocationMaps");

            migrationBuilder.DropTable(
                name: "VipPackages");

            migrationBuilder.DropTable(
                name: "Blogs");

            migrationBuilder.DropTable(
                name: "Shops");

            migrationBuilder.DropTable(
                name: "AccountExercises");

            migrationBuilder.DropTable(
                name: "ExerciseGroupExercises");

            migrationBuilder.DropTable(
                name: "NutritionGroups");

            migrationBuilder.DropTable(
                name: "Conversations");

            migrationBuilder.DropTable(
                name: "TrainerTimeSlots");

            migrationBuilder.DropTable(
                name: "ShopCategories");

            migrationBuilder.DropTable(
                name: "ExerciseGroups");

            migrationBuilder.DropTable(
                name: "Exercises");

            migrationBuilder.DropTable(
                name: "TrainersPT");

            migrationBuilder.DropTable(
                name: "MuscleGroups");

            migrationBuilder.DropTable(
                name: "ExerciseCategories");

            migrationBuilder.DropTable(
                name: "Accounts");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
