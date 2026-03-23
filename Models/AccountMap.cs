namespace GFY_GymForYou.Models
{
    public class AccountMap
    {
        public int AccountId { get; set; }
        public int LocationMapId { get; set; }

        public Account Account { get; set; }
        public LocationMap LocationMap { get; set; }
    }
}
