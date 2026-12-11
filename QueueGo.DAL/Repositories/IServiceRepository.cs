using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public interface IServiceRepository
    {
        Task<Service?> GetByIdAsync(int serviceId);

        Task<IReadOnlyList<Service>> GetByBranchIdAsync(int branchId, bool activeOnly = false);

        Task<IReadOnlyList<Service>> GetByBusinessIdAsync(int businessId, bool activeOnly = false);

        Task<bool> ExistsByNameAsync(int branchId, string name, int? excludeServiceId = null);

        Task<bool> HasQueueSessionsAsync(int serviceId);

        Task AddAsync(Service service);

        void Update(Service service);

        void Remove(Service service);

        Task<int> SaveChangesAsync();
    }
}
