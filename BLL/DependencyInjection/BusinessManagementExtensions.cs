using Microsoft.Extensions.DependencyInjection;
using QueueGo.DAL.DependencyInjection;
using QueueGo.BLL.Services;

namespace QueueGo.BLL.DependencyInjection;

public static class BusinessManagementExtensions
{
    public static IServiceCollection AddBusinessManagement(
        this IServiceCollection services)
    {
        services.AddBusinessDataAccess();

        services.AddScoped<IBusinessService, BusinessService>();

        services.AddScoped<IBusinessMemberService,
            BusinessMemberService>();

        return services;
    }
}