using Microsoft.EntityFrameworkCore;
using QueueGo.DAL.Data;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly QueueGoDbContext _context;

        public ReviewRepository(QueueGoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Review>> GetByBusinessIdAsync(int businessId)
        {
            return await _context.Reviews
                .Include(r => r.User)
                .Where(r => r.BusinessId == businessId)
                .OrderByDescending(r => r.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> HasUserReviewedBusinessAsync(int userId, int businessId)
        {
            return await _context.Reviews
                .AnyAsync(r => r.UserId == userId && r.BusinessId == businessId);
        }

        public async Task<(double AverageRating, int TotalCount)> GetBusinessRatingSummaryAsync(int businessId)
        {
            var query = _context.Reviews.Where(r => r.BusinessId == businessId);
            var count = await query.CountAsync();
            if (count == 0)
                return (0.0, 0);

            var avg = await query.AverageAsync(r => (double)r.Rating);
            return (Math.Round(avg, 1), count);
        }

        public async Task AddAsync(Review review)
        {
            await _context.Reviews.AddAsync(review);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}