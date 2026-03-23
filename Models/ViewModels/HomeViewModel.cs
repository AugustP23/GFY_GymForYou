using GFY_GymForYou.Models.DTOs;

namespace GFY_GymForYou.Models.ViewModels
{
    public class HomeViewModel
    {
        public AccountCUDTO Account { get; set; }
        public List<ShopDTO> Products { get; set; }
        public List<ExerciseDTO> Exercises { get; set; }
        public List<ExerciseGroupDTO> ExerciseGroups { get; set; }
        public string GeneralWarningMessage { get; set; } // Thông báo thiếu thông tin, lỗi session, bài tập, sản phẩm
        public string TrainerWarningMessage { get; set; } // Cảnh báo trainer đang chờ duyệt
    }
}
