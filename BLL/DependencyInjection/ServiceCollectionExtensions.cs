using Microsoft.Extensions.DependencyInjection;
using QueueGo.BLL.Services;
using QueueGo.DAL.DependencyInjection;
using QueueGo.DAL.Repositories;

namespace QueueGo.BLL.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddQueueGoBusinessLogic(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddQueueGoDataAccess(connectionString);

 feature/business-management
        services.AddBusinessManagement();

        // Repositories
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();

        // Services
        services.AddScoped<IUserRoleService, UserRoleService>();
        services.AddScoped<IReviewService, ReviewService>();
 main

        return services;
    }
}