using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QueueGo.BLL.Services;
using QueueGo.ViewModels;

namespace QueueGo.Controllers
{
    public class BusinessController : Controller
    {
        private readonly IBusinessService _businessService;

        public BusinessController(
            IBusinessService businessService)
        {
            _businessService = businessService;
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
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var businesses = await _businessService
                .GetApprovedAsync();

            return View(businesses);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var business = await _businessService
                .GetApprovedByIdAsync(id);

            if (business == null)
                return NotFound();

            return View(business);
        }

        [HttpGet]
        [Authorize]
        public IActionResult Create()
        {
            return View(new BusinessViewModel());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            BusinessViewModel model)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _businessService.CreateAsync(
                    model.Name,
                    model.Description,
                    model.BusinessType,
                    userId.Value);

                TempData["Success"] =
                    "Business registration submitted for approval.";

                return RedirectToAction(nameof(Index));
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
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            try
            {
                var business = await _businessService.GetOwnedBusinessAsync(id, userId.Value);
                if (business == null)
                    return NotFound();

                return View(new BusinessViewModel
                {
                    BusinessId = business.BusinessId,
                    Name = business.Name,
                    Description = business.Description,
                    BusinessType = business.BusinessType
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, BusinessViewModel model)
        {
            if (id != model.BusinessId)
                return BadRequest();

            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                await _businessService.UpdateAsync(
                    id, model.Name, model.Description, model.BusinessType, userId.Value);
                TempData["Success"] = "Business updated successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            try
            {
                var business = await _businessService.GetOwnedBusinessAsync(id, userId.Value);
                return business == null ? NotFound() : View(business);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPost]
        [Authorize]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            try
            {
                await _businessService.DeleteAsync(id, userId.Value);
                TempData["Success"] = "Business deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Pending()
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            try
            {
                var businesses = await _businessService
                    .GetPendingAsync(userId.Value);

                return View(businesses);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            try
            {
                await _businessService
                    .ApproveAsync(id, userId.Value);

                TempData["Success"] = "Business approved.";
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Pending));
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var userId = GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            try
            {
                await _businessService
                    .RejectAsync(id, userId.Value);

                TempData["Success"] = "Business rejected.";
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (ArgumentException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Pending));
        }
    }
}