using Microsoft.Extensions.DependencyInjection;
using QueueGo.DAL.Repositories;

namespace QueueGo.DAL.DependencyInjection;

public static class BusinessDataAccessExtensions
{
    public static IServiceCollection AddBusinessDataAccess(
        this IServiceCollection services)
    {
        services.AddScoped<IBusinessRepository, BusinessRepository>();

        services.AddScoped<IBusinessMemberRepository,
            BusinessMemberRepository>();

        return services;
    }
}