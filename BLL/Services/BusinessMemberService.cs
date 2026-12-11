using QueueGo.BLL.Constants;
using QueueGo.DAL.Models;
using QueueGo.DAL.Repositories;

namespace QueueGo.BLL.Services
{
    public class BusinessMemberService : IBusinessMemberService
    {
        private readonly IBusinessRepository _businessRepository;
        private readonly IBusinessMemberRepository _memberRepository;
        private readonly IBusinessService _businessService;

        public BusinessMemberService(
            IBusinessRepository businessRepository,
            IBusinessMemberRepository memberRepository,
            IBusinessService businessService)
        {
            _businessRepository = businessRepository;
            _memberRepository = memberRepository;
            _businessService = businessService;
        }

        public async Task<IEnumerable<BusinessMember>> GetMembersAsync(
            int businessId, int ownerId)
        {
            await EnsureOwnerAsync(businessId, ownerId);

            return await _memberRepository
                .GetByBusinessIdAsync(businessId);
        }

        public async Task<bool> IsMemberAsync(
            int businessId, int userId)
        {
            return await _memberRepository
                .ExistsAsync(businessId, userId);
        }

        public async Task AddMemberAsync(
            int businessId, int userId, int ownerId)
        {
            await EnsureOwnerAsync(businessId, ownerId);

            if (!await _memberRepository.UserExistsAsync(userId))
            {
                throw new ArgumentException("User not found.");
            }

            if (!await _memberRepository.UserHasRoleAsync(
                userId, BusinessRoles.StaffMember))
            {
                throw new InvalidOperationException(
                    "User must have the staff member role.");
            }

            if (await _memberRepository.UserHasRoleAsync(
                userId, BusinessRoles.BusinessOwner))
            {
                throw new InvalidOperationException(
                    "Mixed owner and staff roles are not supported.");
            }

            if (await _memberRepository.ExistsAsync(
                businessId, userId))
            {
                throw new InvalidOperationException(
                    "User is already a business member.");
            }

            var member = new BusinessMember
            {
                BusinessId = businessId,
                UserId = userId
            };

            await _memberRepository.AddAsync(member);
            await _memberRepository.SaveChangesAsync();
        }

        public async Task RemoveMemberAsync(
            int businessId, int userId, int ownerId)
        {
            await EnsureOwnerAsync(businessId, ownerId);

            if (userId == ownerId)
            {
                throw new InvalidOperationException(
                    "You cannot remove your own membership.");
            }

            if (await _memberRepository.UserHasRoleAsync(
                userId, BusinessRoles.BusinessOwner))
            {
                throw new InvalidOperationException(
                    "Business owners cannot be removed.");
            }

            var member = await _memberRepository
                .GetAsync(businessId, userId);

            if (member == null)
            {
                throw new ArgumentException(
                    "Business member not found.");
            }

            _memberRepository.Delete(member);
            await _memberRepository.SaveChangesAsync();
        }

        private async Task EnsureOwnerAsync(
            int businessId, int ownerId)
        {
            if (!await _businessService.IsOwnerAsync(
                businessId, ownerId))
            {
                throw new UnauthorizedAccessException(
                    "Access denied.");
            }

            var business = await _businessRepository
                .GetByIdAsync(businessId);

            if (business == null)
            {
                throw new ArgumentException(
                    "Business not found.");
            }

            if (business.ApprovalStatus != "Approved")
            {
                throw new InvalidOperationException(
                    "Business must be approved.");
            }

            // Fail closed until ownership can be proven reliably.
            throw new UnauthorizedAccessException(
                "Ownership verification is not finalized.");
        }
    }
}