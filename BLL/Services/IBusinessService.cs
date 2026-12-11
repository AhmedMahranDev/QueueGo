using QueueGo.DAL.Models;

namespace QueueGo.BLL.Services
{
    public interface IBusinessService
    {
        Task<IEnumerable<Business>> GetApprovedAsync();

        Task<Business?> GetApprovedByIdAsync(int businessId);

        Task<IEnumerable<Business>> GetPendingAsync(int adminId);

        Task<Business> CreateAsync(
            string name,
            string description,
            string businessType,
            int ownerId);

        Task<bool> IsOwnerAsync(
            int businessId,
            int userId);

        Task<Business?> GetOwnedBusinessAsync(
            int businessId,
            int ownerId);

        Task UpdateAsync(
            int businessId,
            string name,
            string description,
            string businessType,
            int ownerId);

        Task DeleteAsync(
            int businessId,
            int ownerId);

        Task ApproveAsync(
            int businessId,
            int adminId);

        Task RejectAsync(
            int businessId,
            int adminId);
    }
}