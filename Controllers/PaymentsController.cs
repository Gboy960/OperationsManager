using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//using GoshawOperationsManager.Data;
using GoshawOperationsManager.Models;
using GoshawOperationsManager.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using GoshawOperationsManager_MVC.Data;

namespace GoshawOperationsManager.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly GoshawDbContext _context;

        public PaymentsController(GoshawDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new PaymentPageViewModel
            {
                Payments = await _context.Payments
                    .Include(p => p.Client)
                    .Include(p => p.Job)
                    .ToListAsync(),

                Clients = await _context.Clients
                    .Select(c => new SelectListItem
                    {
                        Value = c.ClientID.ToString(),
                        Text = c.Full_Name
                    }).ToListAsync(),

                Jobs = await _context.Jobs
                    .Select(j => new SelectListItem
                    {
                        Value = j.JobID.ToString(),
                        Text = $"Job #{j.JobID} - {j.JobStatus}"
                    }).ToListAsync()
            };

            return View(viewModel);
        }

        //[HttpPost]
        //public async Task<IActionResult> Create(PaymentPageViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Payments.Add(model.NewPayment);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction("Index");
        //    }

        //    model.Payments = await _context.Payments
        //        .Include(p => p.Client)
        //        .Include(p => p.Job)
        //        .ToListAsync();

        //    model.Clients = await _context.Clients
        //        .Select(c => new SelectListItem
        //        {
        //            Value = c.ClientID.ToString(),
        //            Text = c.Full_Name
        //        }).ToListAsync();

        //    model.Jobs = await _context.Jobs
        //        .Select(j => new SelectListItem
        //        {
        //            Value = j.JobID.ToString(),
        //            Text = $"Job #{j.JobID} - {j.JobStatus}"
        //        }).ToListAsync();

        //    return View("Index", model);
        //}

        [HttpPost]
        public async Task<IActionResult> Create(PaymentPageViewModel model)
        {
            Console.WriteLine("POST: Add Payment");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("❌ ModelState Invalid");
                foreach (var error in ModelState)
                {
                    foreach (var e in error.Value.Errors)
                    {
                        Console.WriteLine($" - {error.Key}: {e.ErrorMessage}");
                    }
                }
            }

            if (ModelState.IsValid)
            {
                _context.Payments.Add(model.NewPayment);
                var result = await _context.SaveChangesAsync();
                Console.WriteLine($"✅ Payment saved — rows affected: {result}");

                return RedirectToAction("Index");
            }

            // Reload dropdowns
            model.Payments = await _context.Payments.Include(p => p.Client).Include(p => p.Job).ToListAsync();
            model.Clients = await _context.Clients.Select(c => new SelectListItem
            {
                Value = c.ClientID.ToString(),
                Text = c.Full_Name
            }).ToListAsync();

            model.Jobs = await _context.Jobs.Select(j => new SelectListItem
            {
                Value = j.JobID.ToString(),
                Text = $"Job #{j.JobID} - {j.JobStatus}"
            }).ToListAsync();

            return View("Index", model);
        }


        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
                return NotFound();

            var viewModel = new PaymentPageViewModel
            {
                NewPayment = payment,
                Clients = await _context.Clients
                    .Select(c => new SelectListItem
                    {
                        Value = c.ClientID.ToString(),
                        Text = c.Full_Name
                    }).ToListAsync(),

                Jobs = await _context.Jobs
                    .Select(j => new SelectListItem
                    {
                        Value = j.JobID.ToString(),
                        Text = $"Job #{j.JobID} - {j.JobStatus}"
                    }).ToListAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(PaymentPageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Clients = await _context.Clients
                    .Select(c => new SelectListItem
                    {
                        Value = c.ClientID.ToString(),
                        Text = c.Full_Name
                    }).ToListAsync();

                model.Jobs = await _context.Jobs
                    .Select(j => new SelectListItem
                    {
                        Value = j.JobID.ToString(),
                        Text = $"Job #{j.JobID} - {j.JobStatus}"
                    }).ToListAsync();

                return View(model);
            }

            var existing = await _context.Payments.FindAsync(model.NewPayment.PaymentID);
            if (existing == null)
                return NotFound();

            // Update manually to avoid EF change tracking issues
            existing.ClientID = model.NewPayment.ClientID;
            existing.JobID = model.NewPayment.JobID;
            existing.AmountPaid = model.NewPayment.AmountPaid;
            existing.PaymentDate = model.NewPayment.PaymentDate;
            existing.PaymentMethod = model.NewPayment.PaymentMethod;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

    }
}
