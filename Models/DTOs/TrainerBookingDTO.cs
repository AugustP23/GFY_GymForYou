namespace GFY_GymForYou.Models.DTOs
{
    public class TrainerBookingDTO
    {
        public int ID { get; set; }
        public int AccountID { get; set; }
        public int TrainerID { get; set; }
        public DateTime BookingDate { get; set; }
        public int DurationMinutes { get; set; }
        public int? TimeSlotID { get; set; }
        public string? Note { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? DayOfWeekVi { get; set; }  // Ví dụ: "Thứ Ba"
        public string? TimeRange { get; set; }    // Ví dụ: "07:00 - 08:00"
        public DateTime? SlotDate { get; set; }
        public string? SlotDateString { get; set; }

        public string Fullname { get; set; }

        public string Mail { get; set; }

        public string Phone { get; set; }

    }

    // Dùng để tạo booking mới
    public class TrainerBookingCreateDTO
    {
        public int AccountID { get; set; }
        public int TrainerID { get; set; }
        public DateTime BookingDate { get; set; }
        public int? TimeSlotID { get; set; }
        public string? Note { get; set; }
    }

    public class TrainerBookingCreateMultipleDTO
    {
        public int AccountID { get; set; }
        public List<TrainerBookingCreateDTO> Bookings { get; set; }
    }
}
