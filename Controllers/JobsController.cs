using GoshawOperationsManager_MVC.Data;
using GoshawOperationsManager_MVC.Models;
using GoshawOperationsManager_MVC.ViewModel;
using GoshawOperationsManager_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GoshawOperationsManager_MVC.Controllers
{
    public class JobsController : Controller
    {
        private readonly GoshawDbContext _context;
        public JobsController(GoshawDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var viewModel = new JobPageViewModel
            {
                Jobs = await _context.Jobs
                    .Include(j => j.Client)
                    .Include(j => j.Service)
                    .ToListAsync(),
                Clients = await _context.Clients
                    .Select(c => new SelectListItem
                    {
                        Value = c.ClientID.ToString(),
                        Text = c.Full_Name
                    }).ToListAsync(),

                Services = await _context.Services
                    .Select(s => new SelectListItem
                    {
                        Value = s.ServiceID.ToString(),
                        Text = s.ServiceName
                    }).ToListAsync()
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(JobPageViewModel model)
        {
            Console.WriteLine("🚨 Create() called");

            Console.WriteLine($"Clients in dropdown: {model.Clients.Count}");
            Console.WriteLine($"Services in dropdown: {model.Services.Count}");

            if (ModelState.IsValid)
            {
                _context.Jobs.Add(model.NewJob);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            model.Jobs = await _context.Jobs
                 .Include(j => j.Client)
                 .Include(j => j.Service)
                 .ToListAsync();

            model.Clients = await _context.Clients
                .Select(c => new SelectListItem
                {
                    Value = c.ClientID.ToString(),
                    Text = c.Full_Name
                }).ToListAsync();

            model.Services = await _context.Services
                .Select(s => new SelectListItem
                {
                    Value = s.ServiceID.ToString(),
                    Text = s.ServiceName
                }).ToListAsync();
            return View("Index", model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job != null)
            {
                _context.Jobs.Remove(job);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
                return NotFound();

            var viewModel = new JobPageViewModel
            {
                NewJob = job,
                Clients = await _context.Clients
                    .Select(c => new SelectListItem
                    {
                        Value = c.ClientID.ToString(),
                        Text = c.Full_Name
                    }).ToListAsync(),

                Services = await _context.Services
                    .Select(s => new SelectListItem
                    {
                        Value = s.ServiceID.ToString(),
                        Text = s.ServiceName
                    }).ToListAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(JobPageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // repopulate dropdowns
                model.Clients = await _context.Clients
                    .Select(c => new SelectListItem
                    {
                        Value = c.ClientID.ToString(),
                        Text = c.Full_Name
                    }).ToListAsync();

                model.Services = await _context.Services
                    .Select(s => new SelectListItem
                    {
                        Value = s.ServiceID.ToString(),
                        Text = s.ServiceName
                    }).ToListAsync();

                return View(model);
            }

            _context.Jobs.Update(model.NewJob);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }



    }
}
