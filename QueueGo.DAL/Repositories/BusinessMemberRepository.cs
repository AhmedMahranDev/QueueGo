using Microsoft.EntityFrameworkCore;
using QueueGo.DAL.Data;
using QueueGo.DAL.Models;

namespace QueueGo.DAL.Repositories
{
    public class BusinessMemberRepository : IBusinessMemberRepository
    {
        private readonly QueueGoDbContext _context;

        public BusinessMemberRepository(QueueGoDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BusinessMember>> GetByBusinessIdAsync(
            int businessId)
        {
            return await _context.BusinessMembers
                .Where(m => m.BusinessId == businessId)
                .ToListAsync();
        }

        public async Task<BusinessMember?> GetAsync(
            int businessId, int userId)
        {
            return await _context.BusinessMembers
                .FindAsync(businessId, userId);
        }

        public async Task<bool> ExistsAsync(
            int businessId, int userId)
        {
            return await _context.BusinessMembers
                .AnyAsync(m => m.BusinessId == businessId
                            && m.UserId == userId);
        }

        public async Task<bool> UserExistsAsync(int userId)
        {
            return await _context.Users
                .AnyAsync(u => u.UserId == userId);
        }

        public async Task<bool> UserHasRoleAsync(
            int userId, string roleName)
        {
            return await _context.UserRoles
                .AnyAsync(ur => ur.UserId == userId
                            && ur.Role.RoleName == roleName);
        }

        public async Task AddAsync(BusinessMember member)
        {
            await _context.BusinessMembers.AddAsync(member);
        }

        public void Delete(BusinessMember member)
        {
            _context.BusinessMembers.Remove(member);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}