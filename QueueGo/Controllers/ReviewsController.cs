using Microsoft.AspNetCore.Mvc;
using QueueGo.BLL.DTOs;
using QueueGo.BLL.Services;

namespace QueueGo.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // GET: /Reviews?businessId=1
        [HttpGet]
        public async Task<IActionResult> Index(int businessId = 1)
        {
            var summary = await _reviewService.GetBusinessReviewsAsync(businessId);
            return View(summary);
        }

        // POST: /Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReviewDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please provide a valid rating (1-5) and comment.";
                return RedirectToAction(nameof(Index), new { businessId = dto.BusinessId > 0 ? dto.BusinessId : 1 });
            }

            try
            {
                await _reviewService.SubmitReviewAsync(dto);
                TempData["SuccessMessage"] = "Your review has been submitted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index), new { businessId = dto.BusinessId });
        }
    }
}