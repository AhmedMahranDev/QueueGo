using QueueGo.BLL.DTOs;
using QueueGo.DAL.Models;
using QueueGo.DAL.Repositories;

namespace QueueGo.BLL.Services
{
    public interface IUserRoleService
    {
        Task<IEnumerable<UserRole>> GetUserRolesAsync(int userId);
        Task AssignRoleAsync(AssignRoleDto dto);
        Task RemoveRoleAsync(int userId, int roleId);
    }

    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRoleRepository _userRoleRepository;

        public UserRoleService(IUserRoleRepository userRoleRepository)
        {
            _userRoleRepository = userRoleRepository;
        }

        public async Task<IEnumerable<UserRole>> GetUserRolesAsync(int userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.", nameof(userId));

            return await _userRoleRepository.GetByUserIdAsync(userId);
        }

        public async Task AssignRoleAsync(AssignRoleDto dto)
        {
            if (dto.UserId <= 0 || dto.RoleId <= 0)
                throw new ArgumentException("UserId and RoleId must be greater than zero.");

            var exists = await _userRoleRepository.ExistsAsync(dto.UserId, dto.RoleId);
            if (exists)
                throw new InvalidOperationException("This role is already assigned to the user.");

            var userRole = new UserRole
            {
                UserId = dto.UserId,
                RoleId = dto.RoleId
            };

            await _userRoleRepository.AddAsync(userRole);
            await _userRoleRepository.SaveChangesAsync();
        }

        public async Task RemoveRoleAsync(int userId, int roleId)
        {
            var existing = await _userRoleRepository.GetAsync(userId, roleId);
            if (existing == null)
                throw new KeyNotFoundException("User role assignment not found.");

            await _userRoleRepository.RemoveAsync(existing);
            await _userRoleRepository.SaveChangesAsync();
        }
    }
}