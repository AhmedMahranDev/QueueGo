using Microsoft.Extensions.DependencyInjection;
using QueueGo.BLL.Interfaces;
using QueueGo.BLL.Services;
using QueueGo.DAL.Repositories;

namespace QueueGo.BLL.DependencyInjection;

/// <summary>
/// Registrations for the Queue &amp; Ticket feature. Lives in its own file so the shared
/// ServiceCollectionExtensions.cs does not need to be edited by this feature.
/// </summary>
public static class QueueTicketServiceCollectionExtensions
{
    public static IServiceCollection AddQueueTicketFeature(this IServiceCollection services)
    {
        services.AddScoped<IQueueSessionRepository, QueueSessionRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IQueueSessionService, QueueSessionService>();
        services.AddScoped<ITicketService, TicketService>();
        return services;
    }
}
