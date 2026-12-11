using Microsoft.Extensions.DependencyInjection;
using QueueGo.BLL.Interfaces;
using QueueGo.BLL.Services;

namespace QueueGo.BLL.DependencyInjection;

public static class DemoModeServiceCollectionExtensions
{
    public static IServiceCollection AddQueueGoDemoMode(this IServiceCollection services)
    {
        EnsureDatabaseServicesAreNotRegistered(services);

        services.AddSingleton<DemoIdentityStore>();
        services.AddSingleton<IBusinessService, DemoBusinessService>();
        services.AddSingleton<IBusinessMemberService, DemoBusinessMemberService>();
        services.AddSingleton<IBranchService, DemoBranchService>();
        services.AddSingleton<IServiceService, DemoServiceService>();
        services.AddSingleton<IQueueSessionService, DemoQueueSessionService>();
        services.AddSingleton<ITicketService, DemoTicketService>();
        services.AddSingleton<IReviewService, DemoReviewService>();
        services.AddSingleton<IUserRoleService, DemoUserRoleService>();
        return services;
    }

    private static void EnsureDatabaseServicesAreNotRegistered(IServiceCollection services)
    {
        var databaseDescriptors = services
            .Where(descriptor => IsDatabaseType(descriptor.ServiceType)
                || IsDatabaseType(descriptor.ImplementationType))
            .ToList();

        if (databaseDescriptors.Count > 0)
        {
            throw new InvalidOperationException(
                "Demo Mode cannot start because database services are registered.");
        }
    }

    private static bool IsDatabaseType(Type? type)
        => type?.FullName is string fullName
            && (fullName == "QueueGo.DAL.Data.QueueGoDbContext"
                || fullName.StartsWith("QueueGo.DAL.Repositories.", StringComparison.Ordinal));
}
