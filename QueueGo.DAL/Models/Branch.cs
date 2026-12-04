namespace QueueGo.DAL.Models
{
    public class Branch
    {
        public int BranchId { get; set; }

        public int BusinessId { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        // Navigation Properties
        public Business Business { get; set; }

        public ICollection<Service> Services { get; set; }
            = new List<Service>();
    }
}
