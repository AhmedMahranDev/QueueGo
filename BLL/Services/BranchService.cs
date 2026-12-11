using QueueGo.BLL.DTOs;
using QueueGo.BLL.Exceptions;
using QueueGo.BLL.Interfaces;
using QueueGo.DAL.Models;
using QueueGo.DAL.Repositories;

namespace QueueGo.BLL.Services
{
    public class BranchService : IBranchService
    {
        private const int NameMaxLength = 150;
        private const int AddressMaxLength = 250;
        private const int PhoneMaxLength = 20;

        private const string DefaultBranchName = "Main Branch";
        private const string DefaultPlaceholder = "Not specified";

        private readonly IBranchRepository _branches;

        public BranchService(IBranchRepository branches)
        {
            _branches = branches;
        }

        public async Task<BranchDto> GetByIdAsync(int branchId)
        {
            var branch = await _branches.GetByIdAsync(branchId)
                ?? throw CatalogException.NotFound("The branch was not found.");

            return ToDto(branch);
        }

        public async Task<IReadOnlyList<BranchDto>> GetByBusinessAsync(int businessId)
        {
            var branches = await _branches.GetByBusinessIdAsync(businessId);

            return branches.Select(ToDto).ToList();
        }

        public async Task<BranchDto> CreateAsync(CreateBranchDto dto)
        {
            if (dto.BusinessId <= 0)
            {
                throw CatalogException.Validation("A valid business is required.");
            }

            var name = RequireText(dto.Name, "Branch name", NameMaxLength);
            var address = RequireText(dto.Address, "Address", AddressMaxLength);
            var phone = RequireText(dto.PhoneNumber, "Phone number", PhoneMaxLength);

            if (await _branches.ExistsByNameAsync(dto.BusinessId, name))
            {
                throw CatalogException.Conflict("This business already has a branch with the same name.");
            }

            var branch = new Branch
            {
                BusinessId = dto.BusinessId,
                Name = name,
                Address = address,
                PhoneNumber = phone
            };

            await _branches.AddAsync(branch);
            await _branches.SaveChangesAsync();

            return ToDto(branch);
        }

        public async Task<BranchDto> CreateDefaultBranchAsync(int businessId)
        {
            if (businessId <= 0)
            {
                throw CatalogException.Validation("A valid business is required.");
            }

            var existing = await _branches.GetByBusinessIdAsync(businessId);

            if (existing.Count > 0)
            {
                var main = existing.FirstOrDefault(branch => branch.Name == DefaultBranchName)
                    ?? existing[0];

                return ToDto(main);
            }

            var branch = new Branch
            {
                BusinessId = businessId,
                Name = DefaultBranchName,
                Address = DefaultPlaceholder,
                PhoneNumber = DefaultPlaceholder
            };

            await _branches.AddAsync(branch);
            await _branches.SaveChangesAsync();

            return ToDto(branch);
        }

        public async Task<BranchDto> UpdateAsync(UpdateBranchDto dto)
        {
            var branch = await _branches.GetByIdAsync(dto.BranchId)
                ?? throw CatalogException.NotFound("The branch was not found.");

            var name = RequireText(dto.Name, "Branch name", NameMaxLength);
            var address = RequireText(dto.Address, "Address", AddressMaxLength);
            var phone = RequireText(dto.PhoneNumber, "Phone number", PhoneMaxLength);

            if (await _branches.ExistsByNameAsync(branch.BusinessId, name, branch.BranchId))
            {
                throw CatalogException.Conflict("This business already has a branch with the same name.");
            }

            branch.Name = name;
            branch.Address = address;
            branch.PhoneNumber = phone;

            await _branches.SaveChangesAsync();

            return ToDto(branch);
        }

        public async Task DeleteAsync(int branchId)
        {
            var branch = await _branches.GetByIdAsync(branchId)
                ?? throw CatalogException.NotFound("The branch was not found.");

            if (await _branches.HasServicesAsync(branchId))
            {
                throw CatalogException.Conflict(
                    "This branch still has services. Remove or move its services before deleting it.");
            }

            _branches.Remove(branch);
            await _branches.SaveChangesAsync();
        }

        private static string RequireText(string? value, string fieldName, int maxLength)
        {
            var text = value?.Trim();

            if (string.IsNullOrEmpty(text))
            {
                throw CatalogException.Validation($"{fieldName} is required.");
            }

            if (text.Length > maxLength)
            {
                throw CatalogException.Validation(
                    $"{fieldName} must not exceed {maxLength} characters.");
            }

            return text;
        }

        private static BranchDto ToDto(Branch branch) => new()
        {
            BranchId = branch.BranchId,
            BusinessId = branch.BusinessId,
            Name = branch.Name,
            Address = branch.Address,
            PhoneNumber = branch.PhoneNumber
        };
    }
}
