using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QueueGo.BLL.DTOs;
using QueueGo.BLL.Exceptions;
using QueueGo.BLL.Interfaces;
using QueueGo.ViewModels;

namespace QueueGo.Controllers
{
    public class QueueSessionsController : Controller
    {
        private readonly IQueueSessionService _sessions;
        private readonly ITicketService _tickets;

        public QueueSessionsController(IQueueSessionService sessions, ITicketService tickets)
        {
            _sessions = sessions;
            _tickets = tickets;
        }

        public async Task<IActionResult> Index(int? serviceId, string? status)
        {
            ViewBag.Status = status;
            return View(await _sessions.GetSessionsAsync(serviceId, status));
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                return View(await _sessions.GetQueueInfoAsync(id));
            }
            catch (QueueNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var vm = new CreateQueueSessionViewModel();
            await FillServicesAsync(vm);
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateQueueSessionViewModel vm)
        {
            if (!TimeSpan.TryParse(vm.StartTime, out var start))
                ModelState.AddModelError(nameof(vm.StartTime), "Invalid start time.");

            if (ModelState.IsValid)
            {
                try
                {
                    var id = await _sessions.CreateSessionAsync(new CreateQueueSessionDto
                    {
                        ServiceId = vm.ServiceId!.Value,
                        SessionDate = vm.SessionDate!.Value,
                        StartTime = start
                    });
                    TempData["Success"] = "Queue session created.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                catch (QueueBusinessException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            await FillServicesAsync(vm);
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CallNext(int id)
        {
            try
            {
                var ticket = await _tickets.CallNextAsync(id);
                if (ticket is null)
                    TempData["Error"] = "No tickets are waiting.";
                else
                    TempData["Success"] = $"Ticket #{ticket.TicketNumber} has been called.";
            }
            catch (QueueBusinessException ex) { TempData["Error"] = ex.Message; }
            catch (QueueNotFoundException) { return NotFound(); }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Close(int id)
        {
            try
            {
                await _sessions.CloseSessionAsync(id);
                TempData["Success"] = "Queue session closed.";
            }
            catch (QueueBusinessException ex) { TempData["Error"] = ex.Message; }
            catch (QueueNotFoundException) { return NotFound(); }

            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task FillServicesAsync(CreateQueueSessionViewModel vm)
        {
            var services = await _sessions.GetServiceOptionsAsync();
            vm.Services = services
                .Select(s => new SelectListItem(s.DisplayName, s.ServiceId.ToString(), s.ServiceId == vm.ServiceId))
                .ToList();
        }
    }
}
