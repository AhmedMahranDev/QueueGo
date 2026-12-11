using QueueGo.BLL.DTOs;

namespace QueueGo.BLL.Interfaces
{
    public interface IBranchService
    {
        Task<BranchDto> GetByIdAsync(int branchId);

        Task<IReadOnlyList<BranchDto>> GetByBusinessAsync(int businessId);

        Task<BranchDto> CreateAsync(CreateBranchDto dto);

        /// <summary>
        /// Creates the automatic "Main Branch" for a business. If the business
        /// already has a branch, the existing one is returned (safe to call twice).
        /// </summary>
        Task<BranchDto> CreateDefaultBranchAsync(int businessId);

        Task<BranchDto> UpdateAsync(UpdateBranchDto dto);

        Task DeleteAsync(int branchId);
    }
}
