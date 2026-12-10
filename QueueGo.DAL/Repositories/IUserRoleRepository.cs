using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public interface IUserRoleRepository
    {
        Task<IEnumerable<UserRole>> GetByUserIdAsync(int userId);
        Task<UserRole?> GetAsync(int userId, int roleId);
        Task<bool> ExistsAsync(int userId, int roleId);
        Task AddAsync(UserRole userRole);
        Task RemoveAsync(UserRole userRole);
        Task SaveChangesAsync();
    }
}