using QueueGo.DAL.Models;

namespace QueueGo.BLL.Services
{
    public interface IBusinessMemberService
    {
        Task<IEnumerable<BusinessMember>> GetMembersAsync(
            int businessId, int ownerId);

        Task<bool> IsMemberAsync(
            int businessId, int userId);

        Task AddMemberAsync(
            int businessId, int userId, int ownerId);

        Task RemoveMemberAsync(
            int businessId, int userId, int ownerId);
    }
}