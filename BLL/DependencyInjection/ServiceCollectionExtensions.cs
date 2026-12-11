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
        // Database
        services.AddQueueGoDataAccess(connectionString);

        // Business Management
        services.AddBusinessManagement();

        // Catalog Management
        services.AddCatalogManagement();

        // Queue and Ticket
        services.AddQueueTicketFeature();

        // User Roles and Reviews
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();

        services.AddScoped<IUserRoleService, UserRoleService>();
        services.AddScoped<IReviewService, ReviewService>();

        return services;
    }
}
