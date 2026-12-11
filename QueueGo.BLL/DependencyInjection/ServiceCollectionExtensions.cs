using Microsoft.Extensions.DependencyInjection;
using QueueGo.DAL.DependencyInjection;

namespace QueueGo.BLL.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddQueueGoBusinessLogic(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddQueueGoDataAccess(connectionString);

            return services;
        }
    }
}
