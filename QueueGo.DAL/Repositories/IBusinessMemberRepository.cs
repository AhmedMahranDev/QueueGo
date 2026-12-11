using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public interface IBusinessMemberRepository
    {
        Task<IEnumerable<BusinessMember>> GetByBusinessIdAsync(
            int businessId);

        Task<BusinessMember?> GetAsync(
            int businessId, int userId);

        Task<bool> ExistsAsync(
            int businessId, int userId);

        Task<bool> UserExistsAsync(int userId);

        Task<bool> UserHasRoleAsync(int userId, string roleName);

        Task AddAsync(BusinessMember member);

        void Delete(BusinessMember member);

        Task<int> SaveChangesAsync();
    }
}