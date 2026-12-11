using Microsoft.Extensions.DependencyInjection;
using QueueGo.BLL.Interfaces;
using QueueGo.BLL.Services;
using QueueGo.DAL.DependencyInjection;

namespace QueueGo.BLL.DependencyInjection;

public static class CatalogManagementExtensions
{
    public static IServiceCollection AddCatalogManagement(
        this IServiceCollection services)
    {
        services.AddCatalogDataAccess();

        services.AddScoped<IBranchService, BranchService>();

        services.AddScoped<IServiceService, ServiceService>();

        return services;
    }
}
