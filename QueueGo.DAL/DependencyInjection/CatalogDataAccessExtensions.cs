using Microsoft.Extensions.DependencyInjection;
using QueueGo.DAL.Repositories;

namespace QueueGo.DAL.DependencyInjection;

public static class CatalogDataAccessExtensions
{
    public static IServiceCollection AddCatalogDataAccess(
        this IServiceCollection services)
    {
        services.AddScoped<IBranchRepository, BranchRepository>();

        services.AddScoped<IServiceRepository, ServiceRepository>();

        return services;
    }
}
