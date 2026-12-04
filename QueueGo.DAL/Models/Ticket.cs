namespace QueueGo.DAL.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }

        public int QueueSessionId { get; set; }

        public int UserId { get; set; }

        public int TicketNumber { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        // Navigation Properties
        public QueueSession QueueSession { get; set; }

        public User User { get; set; }
    }
}
