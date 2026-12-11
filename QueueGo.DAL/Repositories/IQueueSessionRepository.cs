using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public interface IQueueSessionRepository
    {
        /// <summary>Returns sessions (with Service/Branch/Business and Tickets), newest first.</summary>
        Task<List<QueueSession>> GetAllAsync(int? serviceId = null, string? status = null);

        /// <summary>Returns one session with Service/Branch/Business and Tickets (with Users).</summary>
        Task<QueueSession?> GetByIdAsync(int queueSessionId);

        Task<bool> ExistsOpenSessionAsync(int serviceId, DateTime sessionDate);

        /// <summary>Returns the service with its Branch and Business, or null.</summary>
        Task<Service?> GetServiceAsync(int serviceId);

        /// <summary>Active services (with Branch and Business) used to fill the "create session" dropdown.</summary>
        Task<List<Service>> GetActiveServicesAsync();

        Task AddAsync(QueueSession session);

        Task SaveChangesAsync();
    }
}
