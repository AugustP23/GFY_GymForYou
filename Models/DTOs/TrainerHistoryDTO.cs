namespace GFY_GymForYou.Models.DTOs
{
    public class TrainerHistoryDTO
    {
        public int Id { get; set; }
        public int TrainerId { get; set; }
        public string Action { get; set; }
        public string OldData { get; set; }
        public string NewData { get; set; }
        public DateTime ChangeDate { get; set; }
        public int AccountId { get; set; }
        public string Name { get; set; }         // Họ tên của Trainer
        public string Mail { get; set; }         // Email của Trainer hoặc tài khoản
        public string Phone { get; set; }        // Số điện thoại của Trainer hoặc tài khoản
        public DateTime? Birthday { get; set; }  // Ngày sinh của Trainer hoặc tài khoản
        public string Status { get; set; }
    }

    public class TrainerHistoryCreateDTO
    {
        public int TrainerId { get; set; }
        public string Action { get; set; }
        public string OldData { get; set; }
        public string NewData { get; set; }
        public int AccountId { get; set; }
        public DateTime ChangeDate { get; set; }
    }
}