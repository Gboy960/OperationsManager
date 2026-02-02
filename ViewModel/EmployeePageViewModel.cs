//using GoshawOperationsManager_MVC.Models.ViewModel;
using GoshawOperationsManager_MVC.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GoshawOperationsManager_MVC.ViewModels
{
    public class EmployeePageViewModel
    {
        public Employee NewEmployee { get; set; } = new();
        public List<Employee> Employees { get; set; } = new();
    }
}
