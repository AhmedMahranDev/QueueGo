using QueueGo.BLL.DTOs;

namespace QueueGo.BLL.Interfaces
{
    public interface ITicketService
    {
        Task<TicketDto> IssueTicketAsync(IssueTicketDto dto);
        Task<TicketDto> GetTicketAsync(int ticketId);
        Task<List<TicketDto>> GetUserTicketsAsync(int userId);

        /// <summary>Calls the waiting ticket with the lowest number. Returns null when nobody is waiting.</summary>
        Task<TicketDto?> CallNextAsync(int queueSessionId);

        Task StartServingAsync(int ticketId);
        Task CompleteAsync(int ticketId);
        Task CancelAsync(int ticketId);
    }
}
