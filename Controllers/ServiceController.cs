using Microsoft.AspNetCore.Mvc;
//using GoshawOperationsManager.Data;
using GoshawOperationsManager.Models;
using GoshawOperationsManager.ViewModels;
using Microsoft.EntityFrameworkCore;
using GoshawOperationsManager_MVC.Data;
using GoshawOperationsManager_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using GoshawOperationsManager_MVC.Models;

namespace GoshawOperationsManager_MVC.Controllers
{
    public class ServicesController : Controller
    {
        private readonly GoshawDbContext _context;

        public ServicesController(GoshawDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new ServicePageViewModel
            {
                Services = await _context.Services.ToListAsync(),
                NewService = new Service()
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ServicePageViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Services.Add(model.NewService);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            model.Services = await _context.Services.ToListAsync();
            return View("Index", model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
                return NotFound();

            var isInUse = await _context.Jobs.AnyAsync(j => j.ServiceID == id);
            if (isInUse)
            {
                TempData["Error"] = "Cannot delete service — it's assigned to one or more jobs.";
                return RedirectToAction("Index");
            }

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Edit(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Service updatedService)
        {
            if (!ModelState.IsValid)
                return View(updatedService);

            //_context.Services.Update(UpdatedService);
            //await _context.SaveChangesAsync();
            var existing = await _context.Services.FindAsync(updatedService.ServiceID);
            if (existing == null) return NotFound();

            // Update only what's changed
            existing.ServiceName = updatedService.ServiceName;
            existing.ServicePrice = updatedService.ServicePrice;
            existing.ServiceDescription = updatedService.ServiceDescription;

            await _context.SaveChangesAsync();


            return RedirectToAction("Index");
        }
    }
}
