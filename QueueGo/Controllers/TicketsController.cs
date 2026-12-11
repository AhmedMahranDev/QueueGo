using Microsoft.AspNetCore.Mvc;
using QueueGo.BLL.DTOs;
using QueueGo.BLL.Exceptions;
using QueueGo.BLL.Interfaces;
using QueueGo.ViewModels;

namespace QueueGo.Controllers
{
    public class TicketsController : Controller
    {
        private readonly ITicketService _tickets;

        public TicketsController(ITicketService tickets)
        {
            _tickets = tickets;
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                return View(await _tickets.GetTicketAsync(id));
            }
            catch (QueueNotFoundException)
            {
                return NotFound();
            }
        }

        // TEMPORARY: userId comes from the query string until authentication is available.
        public async Task<IActionResult> MyTickets(int? userId)
        {
            ViewBag.UserId = userId;
            if (userId is null)
                return View(new List<TicketDto>());

            return View(await _tickets.GetUserTicketsAsync(userId.Value));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Issue(IssueTicketViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = string.Join(" ", ModelState.Values
                    .SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction("Details", "QueueSessions", new { id = vm.QueueSessionId });
            }

            try
            {
                var ticket = await _tickets.IssueTicketAsync(new IssueTicketDto
                {
                    QueueSessionId = vm.QueueSessionId,
                    UserId = vm.UserId!.Value
                });
                TempData["Success"] = $"Your ticket number is #{ticket.TicketNumber}.";
                return RedirectToAction(nameof(Details), new { id = ticket.TicketId });
            }
            catch (QueueBusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (QueueNotFoundException)
            {
                return NotFound();
            }

            return RedirectToAction("Details", "QueueSessions", new { id = vm.QueueSessionId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> StartServing(int id, int sessionId)
            => ChangeAsync(() => _tickets.StartServingAsync(id), sessionId, "Ticket is now being served.");

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Complete(int id, int sessionId)
            => ChangeAsync(() => _tickets.CompleteAsync(id), sessionId, "Ticket completed.");

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Cancel(int id, int sessionId)
            => ChangeAsync(() => _tickets.CancelAsync(id), sessionId, "Ticket cancelled.");

        private async Task<IActionResult> ChangeAsync(Func<Task> action, int sessionId, string successMessage)
        {
            try
            {
                await action();
                TempData["Success"] = successMessage;
            }
            catch (QueueBusinessException ex) { TempData["Error"] = ex.Message; }
            catch (QueueNotFoundException) { return NotFound(); }

            return RedirectToAction("Details", "QueueSessions", new { id = sessionId });
        }
    }
}
