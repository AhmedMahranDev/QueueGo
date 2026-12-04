namespace QueueGo.DAL.Models
{
    public class BusinessMember
    {
        public int BusinessId { get; set; }

        public int UserId { get; set; }

        // Navigation Properties
        public Business Business { get; set; }

        public User User { get; set; }
    }
}
