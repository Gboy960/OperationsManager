using System.Diagnostics;
using GoshawOperationsManager_MVC.Data;
using GoshawOperationsManager_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoshawOperationsManager_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly GoshawDbContext _context;

        public HomeController(GoshawDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var totalClients = await _context.Clients.CountAsync();
            var totalJobs = await _context.Jobs.CountAsync();           // if you’ve added Jobs model
            var totalRevenue = await _context.Payments.SumAsync(p => p.AmountPaid);  // if Payments exist

            ViewBag.TotalClients = totalClients;
            ViewBag.TotalJobs = totalJobs;
            ViewBag.TotalRevenue = totalRevenue;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
