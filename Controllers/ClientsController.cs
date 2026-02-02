using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GoshawOperationsManager_MVC.Data;
using GoshawOperationsManager_MVC.ViewModel;
//using GoshawOperationsManager_MVC.Models.ViewModel;
using GoshawOperationsManager_MVC.Models;

namespace GoshawOperationsManager_MVC.Controllers
{
    public class ClientsController : Controller
    {
        private readonly GoshawDbContext _context;

        public ClientsController(GoshawDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new ClientPageViewModel
            {
                Clients = await _context.Clients.ToListAsync(),
                NewClient = new Client()
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ClientPageViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Clients.Add(model.NewClient);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            model.Clients = await _context.Clients.ToListAsync();
            return View("Index", model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            //.Include(c => c.Job) // 👈 if you have navigation
        //.FirstOrDefaultAsync(c => c.ClientID == id);

            if (client == null)
            {
                return NotFound();
                
            }

            var hasJobs = await _context.Jobs.AnyAsync(j => j.ClientID == id);

            if (hasJobs)
            {
                TempData["Error"] = "Cannot delete client. They are linked to existing jobs.";
                return RedirectToAction("Index");
            }

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Edit(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
            {
                return NotFound();
            }
            
            return View(client);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Client updatedClient)
        {
            if (!ModelState.IsValid)
                return View(updatedClient);

            _context.Clients.Update(updatedClient);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

    }
}

