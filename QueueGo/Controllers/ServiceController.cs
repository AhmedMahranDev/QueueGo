using Microsoft.AspNetCore.Mvc;
using QueueGo.BLL.DTOs;
using QueueGo.BLL.Exceptions;
using QueueGo.BLL.Interfaces;
using QueueGo.ViewModels;

namespace QueueGo.Controllers
{
    public class ServiceController : Controller
    {
        private readonly IServiceService _serviceService;
        private readonly IBranchService _branchService;

        public ServiceController(IServiceService serviceService, IBranchService branchService)
        {
            _serviceService = serviceService;
            _branchService = branchService;
        }

        public async Task<IActionResult> Index(int branchId)
        {
            try
            {
                var branch = await _branchService.GetByIdAsync(branchId);
                var services = await _serviceService.GetByBranchAsync(branchId);
                return View(new ServiceListViewModel { Branch = branch, Services = services });
            }
            catch (CatalogException ex) when (ex.ErrorType == CatalogErrorType.NotFound)
            {
                return NotFound();
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                return View(await _serviceService.GetByIdAsync(id));
            }
            catch (CatalogException ex) when (ex.ErrorType == CatalogErrorType.NotFound)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Activate(int id) => ChangeStatus(id, true);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Deactivate(int id) => ChangeStatus(id, false);

        private async Task<IActionResult> ChangeStatus(int id, bool activate)
        {
            try
            {
                var item = await _serviceService.GetByIdAsync(id);
                if (activate) await _serviceService.ActivateAsync(id);
                else await _serviceService.DeactivateAsync(id);

                TempData["Success"] = activate ? "The service was activated." : "The service was deactivated.";
                return RedirectToAction(nameof(Index), new { branchId = item.BranchId });
            }
            catch (CatalogException ex) when (ex.ErrorType == CatalogErrorType.NotFound)
            {
                return NotFound();
            }
        }

        [HttpGet]
        public IActionResult Create(int branchId) => View(new ServiceFormViewModel { BranchId = branchId });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _serviceService.CreateAsync(new CreateServiceDto { BranchId = model.BranchId, Name = model.Name, Description = model.Description, AverageDuration = model.AverageDuration });
                TempData["Success"] = "The service was created.";
                return RedirectToAction(nameof(Index), new { branchId = model.BranchId });
            }
            catch (CatalogException ex) when (ex.ErrorType == CatalogErrorType.NotFound)
            {
                return NotFound();
            }
            catch (CatalogException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var item = await _serviceService.GetByIdAsync(id);
                return View(new ServiceFormViewModel { ServiceId = item.ServiceId, BranchId = item.BranchId, Name = item.Name, Description = item.Description, AverageDuration = item.AverageDuration });
            }
            catch (CatalogException ex) when (ex.ErrorType == CatalogErrorType.NotFound)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ServiceFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _serviceService.UpdateAsync(new UpdateServiceDto { ServiceId = model.ServiceId, Name = model.Name, Description = model.Description, AverageDuration = model.AverageDuration });
                TempData["Success"] = "The service was updated.";
                return RedirectToAction(nameof(Index), new { branchId = model.BranchId });
            }
            catch (CatalogException ex) when (ex.ErrorType == CatalogErrorType.NotFound)
            {
                return NotFound();
            }
            catch (CatalogException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                return View(await _serviceService.GetByIdAsync(id));
            }
            catch (CatalogException ex) when (ex.ErrorType == CatalogErrorType.NotFound)
            {
                return NotFound();
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var item = await _serviceService.GetByIdAsync(id);

                try
                {
                    await _serviceService.DeleteAsync(id);
                    TempData["Success"] = "The service was deleted.";
                }
                catch (CatalogException ex)
                {
                    TempData["Error"] = ex.Message;
                }

                return RedirectToAction(nameof(Index), new { branchId = item.BranchId });
            }
            catch (CatalogException ex) when (ex.ErrorType == CatalogErrorType.NotFound)
            {
                return NotFound();
            }
        }
    }
}
