using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public interface IBranchRepository
    {
        Task<Branch?> GetByIdAsync(int branchId, bool includeServices = false);

        Task<IReadOnlyList<Branch>> GetByBusinessIdAsync(int businessId);

        Task<bool> ExistsByNameAsync(int businessId, string name, int? excludeBranchId = null);

        Task<bool> HasServicesAsync(int branchId);

        Task AddAsync(Branch branch);

        void Update(Branch branch);

        void Remove(Branch branch);

        Task<int> SaveChangesAsync();
    }
}
