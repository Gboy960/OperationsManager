using GoshawOperationsManager_MVC.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GoshawOperationsManager_MVC.ViewModels
{
    public class JobPageViewModel
    {
        public Job NewJob { get; set; } = new();
        public List<Job> Jobs { get; set; } = new();
        public List<SelectListItem> Clients { get; set; } = new();
        public List<SelectListItem> Services { get; set; } = new();
    }
}
