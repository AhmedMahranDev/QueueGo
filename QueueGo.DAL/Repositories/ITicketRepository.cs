using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public interface ITicketRepository
    {
        /// <summary>Returns a tracked ticket with User and QueueSession (+Service).</summary>
        Task<Ticket?> GetByIdAsync(int ticketId);

        /// <summary>Tickets of a session ordered by TicketNumber (with Users).</summary>
        Task<List<Ticket>> GetBySessionAsync(int queueSessionId, params string[] statuses);

        /// <summary>Tickets of a user (with session/service/branch/business), newest first.</summary>
        Task<List<Ticket>> GetByUserAsync(int userId);

        Task<bool> UserExistsAsync(int userId);

        /// <summary>True when the user already holds a non-final ticket (not Completed/Cancelled) in the session.</summary>
        Task<bool> HasActiveTicketAsync(int queueSessionId, int userId);

        /// <summary>Highest ticket number already issued in the session, or 0.</summary>
        Task<int> GetMaxTicketNumberAsync(int queueSessionId);

        /// <summary>Number of Waiting tickets with a smaller ticket number (people ahead).</summary>
        Task<int> CountWaitingAheadAsync(int queueSessionId, int ticketNumber);

        Task AddAsync(Ticket ticket);

        /// <summary>Stops tracking a ticket (used to discard a failed insert before retrying).</summary>
        void Detach(Ticket ticket);

        Task SaveChangesAsync();
    }
}
