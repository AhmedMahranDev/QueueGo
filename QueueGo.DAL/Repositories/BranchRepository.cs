using Microsoft.EntityFrameworkCore;
using QueueGo.DAL.Data;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public class BranchRepository : IBranchRepository
    {
        private readonly QueueGoDbContext _context;

        public BranchRepository(QueueGoDbContext context)
        {
            _context = context;
        }

        public async Task<Branch?> GetByIdAsync(int branchId, bool includeServices = false)
        {
            IQueryable<Branch> query = _context.Branches;

            if (includeServices)
            {
                query = query.Include(branch => branch.Services);
            }

            return await query.FirstOrDefaultAsync(branch => branch.BranchId == branchId);
        }

        public async Task<IReadOnlyList<Branch>> GetByBusinessIdAsync(int businessId)
        {
            return await _context.Branches
                .AsNoTracking()
                .Where(branch => branch.BusinessId == businessId)
                .OrderBy(branch => branch.Name)
                .ToListAsync();
        }

        public async Task<bool> ExistsByNameAsync(int businessId, string name, int? excludeBranchId = null)
        {
            return await _context.Branches.AnyAsync(branch =>
                branch.BusinessId == businessId &&
                branch.Name == name &&
                (excludeBranchId == null || branch.BranchId != excludeBranchId));
        }

        public async Task<bool> HasServicesAsync(int branchId)
        {
            return await _context.Services.AnyAsync(service => service.BranchId == branchId);
        }

        public async Task AddAsync(Branch branch)
        {
            await _context.Branches.AddAsync(branch);
        }

        public void Update(Branch branch)
        {
            _context.Branches.Update(branch);
        }

        public void Remove(Branch branch)
        {
            _context.Branches.Remove(branch);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
