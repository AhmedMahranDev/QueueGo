namespace QueueGo.DAL.Models
{
    public class Service
    {
        public int ServiceId { get; set; }

        public int BranchId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int AverageDuration { get; set; }

        public bool IsActive { get; set; }

        // Navigation Properties
        public Branch Branch { get; set; }

        public ICollection<QueueSession> QueueSessions { get; set; }
            = new List<QueueSession>();
    }
}
