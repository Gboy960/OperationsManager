using GoshawOperationsManager.Models;
using GoshawOperationsManager_MVC.Models;

namespace GoshawOperationsManager_MVC.ViewModels
{
    public class ServicePageViewModel
    {
        public Service NewService { get; set; } = new();
        public List<Service> Services { get; set; } = new();
    }
}
