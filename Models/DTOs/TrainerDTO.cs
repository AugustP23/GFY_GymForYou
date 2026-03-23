using System;
using System.ComponentModel.DataAnnotations;

namespace GFY_GymForYou.Models.DTOs
{
    public class TrainerDTO
    {
        public int ID { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        public int AccountID { get; set; }

        [StringLength(50)]
        public string Experience { get; set; }


        [StringLength(50)]
        public string CategoryPT { get; set; }
        public string Workplace { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        public DateTime CreateDate { get; set; }



        [StringLength(255)] // Phù hợp với TrainerPT.AvatarUrl
        public string AvatarUrl { get; set; }

        public string AccountFullname { get; set; }

        public string Mail { get; set; }
        public string Phone { get; set; }

        //----------------------------------------//
        public string Bio { get; set; }

        public decimal Height { get; set; }

        public decimal Weight { get; set; }

        public List<string> Achievements { get; set; } = new List<string>();

        public DateTime? Birthday { get; set; }

        public int? Age
        {
            get
            {
                if (Birthday == null) return null;
                var today = DateTime.Today;
                int age = today.Year - Birthday.Value.Year;
                if (Birthday.Value.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
        public double AverageStarRating { get; set; }
        public List<BlogDTO> Blogs { get; set; }

        public string SurpriseStatus { get; set; }
    }
}