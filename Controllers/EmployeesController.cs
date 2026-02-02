using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//using GoshawOperationsManager.Data;
using GoshawOperationsManager.Models;
using GoshawOperationsManager.ViewModels;
using GoshawOperationsManager_MVC.Data;
using GoshawOperationsManager_MVC.ViewModels;
using GoshawOperationsManager_MVC.ViewModel;
//using GoshawOperationsManager_MVC.Models.ViewModel;
using GoshawOperationsManager_MVC.Models;

namespace GoshawOperationsManager_MVC.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly GoshawDbContext _context;

        public EmployeesController(GoshawDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new EmployeePageViewModel
            {
                Employees = await _context.Employees.ToListAsync(),
                NewEmployee = new Employee()
            };
            //return Content("EmployeesController is working.");
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EmployeePageViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(model.NewEmployee);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            model.Employees = await _context.Employees.ToListAsync();
            return View("Index", model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Edit(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Employee employee)
        {
            if (!ModelState.IsValid)
                return View(employee);

            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
