namespace QueueGo.BLL.DTOs
{
    public class IssueTicketDto
    {
        public int QueueSessionId { get; set; }
        public int UserId { get; set; }
    }

    public class TicketDto
    {
        public int TicketId { get; set; }
        public int QueueSessionId { get; set; }
        public int TicketNumber { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        // Filled for a single-ticket view
        public string? BusinessName { get; set; }
        public string? BranchName { get; set; }
        public string? ServiceName { get; set; }
        public int? PeopleAhead { get; set; }
        public int? EstimatedWaitMinutes { get; set; }
    }
}
