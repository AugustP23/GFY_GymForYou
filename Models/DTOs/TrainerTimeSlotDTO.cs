namespace GFY_GymForYou.Models.DTOs
{
    public class TrainerTimeSlotDTO
    {
        public int ID { get; set; }
        public int TrainerID { get; set; }
        public DateTime? Date { get; set; }
        public string DayOfWeek { get; set; }      // e.g. "Monday", "Tuesday"
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Status { get; set; } = "Available";
        public string TrainerName { get; set; } = string.Empty; // Tên của huấn luyện viên
        public TrainerBookingDTO? Booking { get; set; }
    }

    // Dùng để tạo slot mới
    public class TrainerTimeSlotCreateDTO
    {
        public int TrainerID { get; set; }
        public DateTime? Date { get; set; }
        public string? DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal Price { get; set; }
    }

    // Dùng để cập nhật slot
    public class TrainerTimeSlotUpdateDTO
    {
        public int TrainerID { get; set; }
        public int ID { get; set; }
        public string? DayOfWeek { get; set; }
        public DateTime? Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal Price { get; set; }
    }
}
