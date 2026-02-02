using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GoshawOperationsManager_MVC.Data;
using GoshawOperationsManager_MVC.Models;
using GoshawOperationsManager_MVC.Data;
using GoshawOperationsManager_MVC.Models;
using GoshawOperationsManager_MVC.ViewModel;

namespace GoshawOperationsManagerMVC.Controllers
{
    public class InventoryController : Controller
    {
        private readonly GoshawDbContext _context;

        public InventoryController(GoshawDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new InventoryPageViewModel
            {
                Items = await _context.Inventory.ToListAsync(),
                NewItem = new Inventory()
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(InventoryPageViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Inventory.Add(model.NewItem);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            model.Items = await _context.Inventory.ToListAsync();
            return View("Index", model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Inventory.FindAsync(id);
            if (item != null)
            {
                _context.Inventory.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Edit(int id)
        {
            var inventory = await _context.Inventory.FindAsync(id);
            if (inventory == null)
            {
                return NotFound();
            }

            return View(inventory);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Inventory inventory)
        {
            if (!ModelState.IsValid)
                return View(inventory);

            _context.Inventory.Update(inventory);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
