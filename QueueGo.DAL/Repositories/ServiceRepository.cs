using Microsoft.EntityFrameworkCore;
using QueueGo.DAL.Data;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly QueueGoDbContext _context;

        public ServiceRepository(QueueGoDbContext context)
        {
            _context = context;
        }

        public async Task<Service?> GetByIdAsync(int serviceId)
        {
            return await _context.Services
                .Include(service => service.Branch)
                .FirstOrDefaultAsync(service => service.ServiceId == serviceId);
        }

        public async Task<IReadOnlyList<Service>> GetByBranchIdAsync(int branchId, bool activeOnly = false)
        {
            IQueryable<Service> query = _context.Services
                .AsNoTracking()
                .Where(service => service.BranchId == branchId);

            if (activeOnly)
            {
                query = query.Where(service => service.IsActive);
            }

            return await query
                .OrderBy(service => service.Name)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Service>> GetByBusinessIdAsync(int businessId, bool activeOnly = false)
        {
            IQueryable<Service> query = _context.Services
                .AsNoTracking()
                .Include(service => service.Branch)
                .Where(service => service.Branch.BusinessId == businessId);

            if (activeOnly)
            {
                query = query.Where(service => service.IsActive);
            }

            return await query
                .OrderBy(service => service.Name)
                .ToListAsync();
        }

        public async Task<bool> ExistsByNameAsync(int branchId, string name, int? excludeServiceId = null)
        {
            return await _context.Services.AnyAsync(service =>
                service.BranchId == branchId &&
                service.Name == name &&
                (excludeServiceId == null || service.ServiceId != excludeServiceId));
        }

        public async Task<bool> HasQueueSessionsAsync(int serviceId)
        {
            return await _context.QueueSessions.AnyAsync(session => session.ServiceId == serviceId);
        }

        public async Task AddAsync(Service service)
        {
            await _context.Services.AddAsync(service);
        }

        public void Update(Service service)
        {
            _context.Services.Update(service);
        }

        public void Remove(Service service)
        {
            _context.Services.Remove(service);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
