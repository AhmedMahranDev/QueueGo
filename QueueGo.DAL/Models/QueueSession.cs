using System.Net.Sockets;

namespace QueueGo.DAL.Models
{
    public class QueueSession
    {
        public int QueueSessionId { get; set; }

        public int ServiceId { get; set; }

        public DateTime SessionDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan? EndTime { get; set; }

        public string Status { get; set; }

        // Navigation Properties
        public Service Service { get; set; }

        public ICollection<Ticket> Tickets { get; set; }
            = new List<Ticket>();
    }
}
