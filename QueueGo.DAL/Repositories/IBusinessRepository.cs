using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public interface IBusinessRepository
    {
        Task<IEnumerable<Business>> GetAllAsync();

        Task<IEnumerable<Business>> GetApprovedAsync();

        Task<Business?> GetByIdAsync(int businessId);

        Task<bool> HasDependentDataAsync(int businessId);

        Task AddAsync(Business business);

        void Update(Business business);

        void Delete(Business business);

        Task<int> SaveChangesAsync();
    }
}