using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueueGo.BLL.Services;
using QueueGo.ViewModels;

namespace QueueGo.Controllers
{
    [Authorize]
    public class BusinessMembersController : Controller
    {
        private readonly IBusinessMemberService _memberService;

        public BusinessMembersController(
            IBusinessMemberService memberService)
        {
            _memberService = memberService;
        }

        private int? GetCurrentUserId()
        {
            if (User.Identity?.IsAuthenticated != true)
                return null;

            var value = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.TryParse(value, out int userId)
                && userId > 0 ? userId : null;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int businessId)
        {
            var ownerId = GetCurrentUserId();

            if (ownerId == null)
                return Unauthorized();

            try
            {
                var members = await _memberService
                    .GetMembersAsync(businessId, ownerId.Value);

                ViewBag.BusinessId = businessId;

                return View(members);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
            catch (InvalidOperationException)
            {
                return BadRequest("Member management is unavailable.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Add(int businessId)
        {
            var ownerId = GetCurrentUserId();

            if (ownerId == null)
                return Unauthorized();

            try
            {
                await _memberService.GetMembersAsync(
                    businessId, ownerId.Value);

                return View(new BusinessMemberViewModel
                {
                    BusinessId = businessId
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
            catch (InvalidOperationException)
            {
                return BadRequest("Member management is unavailable.");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(
            BusinessMemberViewModel model)
        {
            var ownerId = GetCurrentUserId();

            if (ownerId == null)
                return Unauthorized();

            try
            {
                await _memberService.GetMembersAsync(
                    model.BusinessId, ownerId.Value);

                if (!ModelState.IsValid)
                    return View(model);

                await _memberService.AddMemberAsync(
                    model.BusinessId,
                    model.UserId,
                    ownerId.Value);

                TempData["Success"] =
                    "Member added successfully.";

                return RedirectToAction(nameof(Index),
                    new { businessId = model.BusinessId });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(
            BusinessMemberViewModel model)
        {
            var ownerId = GetCurrentUserId();

            if (ownerId == null)
                return Unauthorized();

            if (!ModelState.IsValid)
                return BadRequest("Invalid member information.");

            try
            {
                await _memberService.RemoveMemberAsync(
                    model.BusinessId,
                    model.UserId,
                    ownerId.Value);

                TempData["Success"] =
                    "Member removed successfully.";
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index),
                new { businessId = model.BusinessId });
        }
    }
}