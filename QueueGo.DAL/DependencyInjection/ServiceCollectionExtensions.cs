using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QueueGo.DAL.Data;

namespace QueueGo.DAL.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddQueueGoDataAccess(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<QueueGoDbContext>(options =>
                options.UseSqlServer(connectionString));

            return services;
        }
    }
}
