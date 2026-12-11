using QueueGo.BLL.Constants;
using QueueGo.DAL.Models;
using QueueGo.DAL.Repositories;

namespace QueueGo.BLL.Services
{
    public class BusinessService : IBusinessService
    {
        private readonly IBusinessRepository _businessRepository;
        private readonly IBusinessMemberRepository _memberRepository;

        public BusinessService(
            IBusinessRepository businessRepository,
            IBusinessMemberRepository memberRepository)
        {
            _businessRepository = businessRepository;
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<Business>> GetApprovedAsync()
        {
            return await _businessRepository.GetApprovedAsync();
        }

        public async Task<Business?> GetApprovedByIdAsync(int businessId)
        {
            var business = await _businessRepository
                .GetByIdAsync(businessId);

            return business?.ApprovalStatus == "Approved"
                ? business : null;
        }

        public async Task<IEnumerable<Business>> GetPendingAsync(int adminId)
        {
            await EnsureAdminAsync(adminId);

            var businesses = await _businessRepository.GetAllAsync();

            return businesses
                .Where(b => b.ApprovalStatus == "Pending")
                .ToList();
        }

        public async Task<Business> CreateAsync(
            string name,
            string description,
            string businessType,
            int ownerId)
        {
            if (!await _memberRepository.UserHasRoleAsync(
                ownerId, BusinessRoles.BusinessOwner))
            {
                throw new UnauthorizedAccessException(
                    "Business owner role is required.");
            }

            if (await _memberRepository.UserHasRoleAsync(
                ownerId, BusinessRoles.StaffMember))
            {
                throw new UnauthorizedAccessException(
                    "Mixed owner and staff roles are not supported.");
            }

            ValidateBusiness(name, description, businessType);

            var business = new Business
            {
                Name = name.Trim(),
                Description = description.Trim(),
                BusinessType = businessType.Trim(),
                ApprovalStatus = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            business.BusinessMembers.Add(new BusinessMember
            {
                UserId = ownerId,
                Business = business
            });

            await _businessRepository.AddAsync(business);
            await _businessRepository.SaveChangesAsync();

            return business;
        }

        public async Task<bool> IsOwnerAsync(
            int businessId, int userId)
        {
            if (!await _memberRepository.UserHasRoleAsync(
                userId, BusinessRoles.BusinessOwner))
            {
                return false;
            }

            if (await _memberRepository.UserHasRoleAsync(
                userId, BusinessRoles.StaffMember))
            {
                return false;
            }

            return await _memberRepository.ExistsAsync(
                businessId, userId);
        }

        public async Task<Business?> GetOwnedBusinessAsync(
            int businessId, int ownerId)
        {
            if (!await IsOwnerAsync(businessId, ownerId))
            {
                throw new UnauthorizedAccessException(
                    "Access denied.");
            }

            return await _businessRepository.GetByIdAsync(businessId);
        }

        public async Task UpdateAsync(
            int businessId,
            string name,
            string description,
            string businessType,
            int ownerId)
        {
            var business = await GetOwnedBusinessAsync(
                businessId, ownerId);

            if (business == null)
            {
                throw new ArgumentException("Business not found.");
            }

            if (business.ApprovalStatus != "Approved")
            {
                throw new InvalidOperationException(
                    "Business must be approved before editing.");
            }

            ValidateBusiness(name, description, businessType);

            business.Name = name.Trim();
            business.Description = description.Trim();
            business.BusinessType = businessType.Trim();

            await _businessRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(
            int businessId, int ownerId)
        {
            var business = await GetOwnedBusinessAsync(
                businessId, ownerId);

            if (business == null)
            {
                throw new ArgumentException("Business not found.");
            }

            if (await _businessRepository.HasDependentDataAsync(businessId))
            {
                throw new InvalidOperationException(
                    "This business has dependent branches or reviews and cannot be deleted.");
            }

            _businessRepository.Delete(business);
            await _businessRepository.SaveChangesAsync();
        }

        public async Task ApproveAsync(
            int businessId, int adminId)
        {
            await EnsureAdminAsync(adminId);

            var business = await _businessRepository
                .GetByIdAsync(businessId);

            if (business == null)
            {
                throw new ArgumentException("Business not found.");
            }

            if (business.ApprovalStatus != "Pending")
            {
                throw new InvalidOperationException(
                    "Only pending businesses can be approved.");
            }

            business.ApprovalStatus = "Approved";

            await _businessRepository.SaveChangesAsync();
        }

        public async Task RejectAsync(
            int businessId, int adminId)
        {
            await EnsureAdminAsync(adminId);

            var business = await _businessRepository
                .GetByIdAsync(businessId);

            if (business == null)
            {
                throw new ArgumentException("Business not found.");
            }

            if (business.ApprovalStatus != "Pending")
            {
                throw new InvalidOperationException(
                    "Only pending businesses can be rejected.");
            }

            business.ApprovalStatus = "Rejected";

            await _businessRepository.SaveChangesAsync();
        }

        private async Task EnsureAdminAsync(int adminId)
        {
            if (!await _memberRepository.UserHasRoleAsync(
                adminId, BusinessRoles.Admin))
            {
                throw new UnauthorizedAccessException(
                    "Administrator role is required.");
            }
        }

        private static void ValidateBusiness(
            string name,
            string description,
            string businessType)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                name.Trim().Length > 150)
            {
                throw new ArgumentException(
                    "Invalid business name.");
            }

            if (string.IsNullOrWhiteSpace(description) ||
                description.Trim().Length > 1000)
            {
                throw new ArgumentException(
                    "Invalid description.");
            }

            if (string.IsNullOrWhiteSpace(businessType) ||
                businessType.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Invalid business type.");
            }
        }
    }
}