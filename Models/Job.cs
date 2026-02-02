using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GoshawOperationsManager.Models;
//using GoshawOperationsManager_MVC.Models.ViewModel;

namespace GoshawOperationsManager_MVC.Models
{
    public class Job
    {
        public int JobID { get; set; } //Primary Key
        [Required]
        public int ClientID { get; set; } //Foreign key
        [Required]
        public int ServiceID { get; set; } //Foreign key
        public DateTime DateScheduled { get; set; }
        public DateTime? DateCompleted { get; set; }
        public string JobStatus { get; set; } = string.Empty;
        public string Jobnotes { get; set; } = string.Empty;

        //Navigation
        [ForeignKey("ClientID")]
        public Client? Client { get; set; }

        [ForeignKey("ServiceID")]
        public Service? Service { get; set; }
    }
}
