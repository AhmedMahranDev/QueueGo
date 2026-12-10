using Microsoft.AspNetCore.Mvc;
using QueueGo.BLL.DTOs;
using QueueGo.BLL.Services;

namespace QueueGo.Controllers
{
    public class UserRolesController : Controller
    {
        private readonly IUserRoleService _userRoleService;

        public UserRolesController(IUserRoleService userRoleService)
        {
            _userRoleService = userRoleService;
        }

        // GET: /UserRoles?userId=1
        [HttpGet]
        public async Task<IActionResult> Index(int userId = 1)
        {
            ViewBag.SelectedUserId = userId;
            var roles = await _userRoleService.GetUserRolesAsync(userId);
            return View(roles);
        }

        // POST: /UserRoles/Assign
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(AssignRoleDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please enter valid User ID and Role ID.";
                return RedirectToAction(nameof(Index), new { userId = dto.UserId > 0 ? dto.UserId : 1 });
            }

            try
            {
                await _userRoleService.AssignRoleAsync(dto);
                TempData["SuccessMessage"] = "Role assigned successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index), new { userId = dto.UserId });
        }

        // POST: /UserRoles/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int userId, int roleId)
        {
            try
            {
                await _userRoleService.RemoveRoleAsync(userId, roleId);
                TempData["SuccessMessage"] = "Role removed successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index), new { userId });
        }
    }
}