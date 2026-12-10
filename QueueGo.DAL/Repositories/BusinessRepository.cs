using Microsoft.EntityFrameworkCore;
using QueueGo.DAL.Data;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public class BusinessRepository : IBusinessRepository
    {
        private readonly QueueGoDbContext _context;

        public BusinessRepository(QueueGoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Business>> GetAllAsync()
        {
            return await _context.Businesses.ToListAsync();
        }

        public async Task<IEnumerable<Business>> GetApprovedAsync()
        {
            return await _context.Businesses
                .Where(b => b.ApprovalStatus == "Approved")
                .ToListAsync();
        }

        public async Task<Business?> GetByIdAsync(int businessId)
        {
            return await _context.Businesses
                .FindAsync(businessId);
        }

        public async Task<bool> HasDependentDataAsync(int businessId)
        {
            var hasBranches = await _context.Branches
                .AnyAsync(b => b.BusinessId == businessId);

            if (hasBranches)
            {
                return true;
            }

            var hasReviews = await _context.Reviews
                .AnyAsync(r => r.BusinessId == businessId);

            return hasReviews;
        }

        public async Task AddAsync(Business business)
        {
            await _context.Businesses.AddAsync(business);
        }

        public void Update(Business business)
        {
            _context.Businesses.Update(business);
        }

        public void Delete(Business business)
        {
            _context.Businesses.Remove(business);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}