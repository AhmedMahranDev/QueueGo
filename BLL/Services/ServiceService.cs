using QueueGo.BLL.DTOs;
using QueueGo.BLL.Exceptions;
using QueueGo.BLL.Interfaces;
using QueueGo.DAL.Models;
using QueueGo.DAL.Repositories;

namespace QueueGo.BLL.Services
{
    public class ServiceService : IServiceService
    {
        private const int NameMaxLength = 150;
        private const int DescriptionMaxLength = 1000;
        private const int MinDurationMinutes = 1;
        private const int MaxDurationMinutes = 600;

        private readonly IServiceRepository _services;
        private readonly IBranchRepository _branches;

        public ServiceService(IServiceRepository services, IBranchRepository branches)
        {
            _services = services;
            _branches = branches;
        }

        public async Task<ServiceDto> GetByIdAsync(int serviceId)
        {
            var service = await _services.GetByIdAsync(serviceId)
                ?? throw CatalogException.NotFound("The service was not found.");

            return ToDto(service);
        }

        public async Task<IReadOnlyList<ServiceDto>> GetByBranchAsync(int branchId, bool activeOnly = false)
        {
            var services = await _services.GetByBranchIdAsync(branchId, activeOnly);

            return services.Select(ToDto).ToList();
        }

        public async Task<IReadOnlyList<ServiceDto>> GetByBusinessAsync(int businessId, bool activeOnly = false)
        {
            var services = await _services.GetByBusinessIdAsync(businessId, activeOnly);

            return services.Select(ToDto).ToList();
        }

        public async Task<ServiceDto> CreateAsync(CreateServiceDto dto)
        {
            var name = RequireText(dto.Name, "Service name", NameMaxLength);
            var description = RequireText(dto.Description, "Description", DescriptionMaxLength);
            ValidateDuration(dto.AverageDuration);

            _ = await _branches.GetByIdAsync(dto.BranchId)
                ?? throw CatalogException.NotFound("The branch was not found.");

            if (await _services.ExistsByNameAsync(dto.BranchId, name))
            {
                throw CatalogException.Conflict("This branch already has a service with the same name.");
            }

            var service = new Service
            {
                BranchId = dto.BranchId,
                Name = name,
                Description = description,
                AverageDuration = dto.AverageDuration,
                IsActive = true
            };

            await _services.AddAsync(service);
            await _services.SaveChangesAsync();

            return ToDto(service);
        }

        public async Task<ServiceDto> UpdateAsync(UpdateServiceDto dto)
        {
            var service = await _services.GetByIdAsync(dto.ServiceId)
                ?? throw CatalogException.NotFound("The service was not found.");

            var name = RequireText(dto.Name, "Service name", NameMaxLength);
            var description = RequireText(dto.Description, "Description", DescriptionMaxLength);
            ValidateDuration(dto.AverageDuration);

            if (await _services.ExistsByNameAsync(service.BranchId, name, service.ServiceId))
            {
                throw CatalogException.Conflict("This branch already has a service with the same name.");
            }

            service.Name = name;
            service.Description = description;
            service.AverageDuration = dto.AverageDuration;

            await _services.SaveChangesAsync();

            return ToDto(service);
        }

        public Task ActivateAsync(int serviceId) => SetActiveAsync(serviceId, true);

        public Task DeactivateAsync(int serviceId) => SetActiveAsync(serviceId, false);

        public async Task DeleteAsync(int serviceId)
        {
            var service = await _services.GetByIdAsync(serviceId)
                ?? throw CatalogException.NotFound("The service was not found.");

            if (await _services.HasQueueSessionsAsync(serviceId))
            {
                throw CatalogException.Conflict(
                    "This service already has queue sessions and cannot be deleted. Deactivate it instead.");
            }

            _services.Remove(service);
            await _services.SaveChangesAsync();
        }

        private async Task SetActiveAsync(int serviceId, bool isActive)
        {
            var service = await _services.GetByIdAsync(serviceId)
                ?? throw CatalogException.NotFound("The service was not found.");

            if (service.IsActive == isActive)
            {
                return;
            }

            service.IsActive = isActive;
            await _services.SaveChangesAsync();
        }

        private static void ValidateDuration(int minutes)
        {
            if (minutes < MinDurationMinutes || minutes > MaxDurationMinutes)
            {
                throw CatalogException.Validation(
                    $"Average duration must be between {MinDurationMinutes} and {MaxDurationMinutes} minutes.");
            }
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

        private static ServiceDto ToDto(Service service) => new()
        {
            ServiceId = service.ServiceId,
            BranchId = service.BranchId,
            Name = service.Name,
            Description = service.Description,
            AverageDuration = service.AverageDuration,
            IsActive = service.IsActive
        };
    }
}
