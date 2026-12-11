using Microsoft.EntityFrameworkCore;
using QueueGo.DAL.Data;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private static readonly string[] FinalStatuses = { "Completed", "Cancelled" };

        private readonly QueueGoDbContext _context;

        public TicketRepository(QueueGoDbContext context)
        {
            _context = context;
        }

        public Task<Ticket?> GetByIdAsync(int ticketId)
        {
            return _context.Tickets
                .Include(t => t.User)
                .Include(t => t.QueueSession).ThenInclude(s => s.Service)
                .FirstOrDefaultAsync(t => t.TicketId == ticketId);
        }

        public Task<List<Ticket>> GetBySessionAsync(int queueSessionId, params string[] statuses)
        {
            var query = _context.Tickets
                .Include(t => t.User)
                .Where(t => t.QueueSessionId == queueSessionId);

            if (statuses is { Length: > 0 })
                query = query.Where(t => statuses.Contains(t.Status));

            return query.OrderBy(t => t.TicketNumber).ToListAsync();
        }

        public Task<List<Ticket>> GetByUserAsync(int userId)
        {
            return _context.Tickets
                .AsNoTracking()
                .Include(t => t.QueueSession).ThenInclude(s => s.Service)
                    .ThenInclude(sv => sv.Branch).ThenInclude(b => b.Business)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public Task<bool> UserExistsAsync(int userId)
        {
            return _context.Users.AnyAsync(u => u.UserId == userId);
        }

        public Task<bool> HasActiveTicketAsync(int queueSessionId, int userId)
        {
            return _context.Tickets.AnyAsync(t =>
                t.QueueSessionId == queueSessionId &&
                t.UserId == userId &&
                !FinalStatuses.Contains(t.Status));
        }

        public async Task<int> GetMaxTicketNumberAsync(int queueSessionId)
        {
            return await _context.Tickets
                .Where(t => t.QueueSessionId == queueSessionId)
                .MaxAsync(t => (int?)t.TicketNumber) ?? 0;
        }

        public Task<int> CountWaitingAheadAsync(int queueSessionId, int ticketNumber)
        {
            return _context.Tickets.CountAsync(t =>
                t.QueueSessionId == queueSessionId &&
                t.Status == "Waiting" &&
                t.TicketNumber < ticketNumber);
        }

        public async Task AddAsync(Ticket ticket)
        {
            await _context.Tickets.AddAsync(ticket);
        }

        public void Detach(Ticket ticket)
        {
            _context.Entry(ticket).State = EntityState.Detached;
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
