using QueueGo.BLL.DTOs;

namespace QueueGo.BLL.Interfaces
{
    public interface IServiceService
    {
        Task<ServiceDto> GetByIdAsync(int serviceId);

        Task<IReadOnlyList<ServiceDto>> GetByBranchAsync(int branchId, bool activeOnly = false);

        Task<IReadOnlyList<ServiceDto>> GetByBusinessAsync(int businessId, bool activeOnly = false);

        Task<ServiceDto> CreateAsync(CreateServiceDto dto);

        Task<ServiceDto> UpdateAsync(UpdateServiceDto dto);

        Task ActivateAsync(int serviceId);

        Task DeactivateAsync(int serviceId);

        Task DeleteAsync(int serviceId);
    }
}
