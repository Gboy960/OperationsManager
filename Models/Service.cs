using GoshawOperationsManager_MVC.Models;

namespace GoshawOperationsManager.Models
{
    public class Service
    {
        public int ServiceID { get; set; } //Primary Key
        public string ServiceName { get; set; } = string.Empty;
        public decimal ServicePrice { get; set; }
        public string ServiceDescription { get; set; } = string.Empty;
        //Navigation
        public ICollection<Job>? Jobs { get; set; } = new List<Job>();
    }
}
