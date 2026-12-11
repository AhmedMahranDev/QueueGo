using Microsoft.AspNetCore.Mvc;
using QueueGo.BLL.DTOs;
using QueueGo.BLL.Exceptions;
using QueueGo.BLL.Interfaces;
using QueueGo.ViewModels;

namespace QueueGo.Controllers
{
    public class BranchController : Controller
    {
        private readonly IBranchService _branchService;

        public BranchController(IBranchService branchService)
        {
            _branchService = branchService;
        }

        public async Task<IActionResult> Index(int businessId)
        {
            var branches = await _branchService.GetByBusinessAsync(businessId);
            return View(new BranchListViewModel { BusinessId = businessId, Branches = branches });
        }

        [HttpGet]
        public IActionResult Create(int businessId) => View(new BranchFormViewModel { BusinessId = businessId });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BranchFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _branchService.CreateAsync(new CreateBranchDto { BusinessId = model.BusinessId, Name = model.Name, Address = model.Address, PhoneNumber = model.PhoneNumber });
                TempData["Success"] = "The branch was created.";
                return RedirectToAction(nameof(Index), new { businessId = model.BusinessId });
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
                var item = await _branchService.GetByIdAsync(id);
                return View(new BranchFormViewModel { BranchId = item.BranchId, BusinessId = item.BusinessId, Name = item.Name, Address = item.Address, PhoneNumber = item.PhoneNumber });
            }
            catch (CatalogException ex) when (ex.ErrorType == CatalogErrorType.NotFound)
            {
                return NotFound();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BranchFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _branchService.UpdateAsync(new UpdateBranchDto { BranchId = model.BranchId, Name = model.Name, Address = model.Address, PhoneNumber = model.PhoneNumber });
                TempData["Success"] = "The branch was updated.";
                return RedirectToAction(nameof(Index), new { businessId = model.BusinessId });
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
                return View(await _branchService.GetByIdAsync(id));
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
                var item = await _branchService.GetByIdAsync(id);

                try
                {
                    await _branchService.DeleteAsync(id);
                    TempData["Success"] = "The branch was deleted.";
                }
                catch (CatalogException ex)
                {
                    TempData["Error"] = ex.Message;
                }

                return RedirectToAction(nameof(Index), new { businessId = item.BusinessId });
            }
            catch (CatalogException ex) when (ex.ErrorType == CatalogErrorType.NotFound)
            {
                return NotFound();
            }
        }
    }
}
