namespace QueueGo.BLL.DTOs
{
    public class CreateQueueSessionDto
    {
        public int ServiceId { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan StartTime { get; set; }
    }

    public class ServiceOptionDto
    {
        public int ServiceId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
    }

    public class QueueSessionListItemDto
    {
        public int QueueSessionId { get; set; }
        public int ServiceId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public DateTime SessionDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public int WaitingCount { get; set; }
        public int TotalTickets { get; set; }
    }

    public class QueueInfoDto
    {
        public int QueueSessionId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public int AverageDurationMinutes { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public int WaitingCount { get; set; }
        public int CompletedCount { get; set; }
        public int CancelledCount { get; set; }
        public int EstimatedWaitMinutes { get; set; }
        public TicketDto? CurrentTicket { get; set; }
        public List<TicketDto> Tickets { get; set; } = new();
    }
}
