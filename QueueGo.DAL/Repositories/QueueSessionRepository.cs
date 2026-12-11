using Microsoft.EntityFrameworkCore;
using QueueGo.DAL.Data;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public class QueueSessionRepository : IQueueSessionRepository
    {
        private readonly QueueGoDbContext _context;

        public QueueSessionRepository(QueueGoDbContext context)
        {
            _context = context;
        }

        public async Task<List<QueueSession>> GetAllAsync(int? serviceId = null, string? status = null)
        {
            var query = _context.QueueSessions
                .AsNoTracking()
                .Include(s => s.Service).ThenInclude(sv => sv.Branch).ThenInclude(b => b.Business)
                .Include(s => s.Tickets)
                .AsQueryable();

            if (serviceId.HasValue)
                query = query.Where(s => s.ServiceId == serviceId.Value);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(s => s.Status == status);

            return await query
                .OrderByDescending(s => s.SessionDate)
                .ThenByDescending(s => s.StartTime)
                .ToListAsync();
        }

        public Task<QueueSession?> GetByIdAsync(int queueSessionId)
        {
            return _context.QueueSessions
                .Include(s => s.Service).ThenInclude(sv => sv.Branch).ThenInclude(b => b.Business)
                .Include(s => s.Tickets).ThenInclude(t => t.User)
                .FirstOrDefaultAsync(s => s.QueueSessionId == queueSessionId);
        }

        public Task<bool> ExistsOpenSessionAsync(int serviceId, DateTime sessionDate)
        {
            var date = sessionDate.Date;
            return _context.QueueSessions.AnyAsync(s =>
                s.ServiceId == serviceId &&
                s.SessionDate == date &&
                s.Status == "Open");
        }

        public Task<Service?> GetServiceAsync(int serviceId)
        {
            return _context.Services
                .Include(s => s.Branch).ThenInclude(b => b.Business)
                .FirstOrDefaultAsync(s => s.ServiceId == serviceId);
        }

        public Task<List<Service>> GetActiveServicesAsync()
        {
            return _context.Services
                .AsNoTracking()
                .Include(s => s.Branch).ThenInclude(b => b.Business)
                .Where(s => s.IsActive)
                .OrderBy(s => s.Branch.Business.Name)
                .ThenBy(s => s.Branch.Name)
                .ThenBy(s => s.Name)
                .ToListAsync();
        }

        public async Task AddAsync(QueueSession session)
        {
            await _context.QueueSessions.AddAsync(session);
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
