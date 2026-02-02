//using GoshawOperationsManager_MVC.Models.ViewModel;
using System.ComponentModel.DataAnnotations;
using GoshawOperationsManager_MVC.Models;

namespace GoshawOperationsManager.Models
{
    public class Payment
    {
        public int PaymentID { get; set; } //Primary Key
        public int JobID { get; set; } //Foreign key
        public int ClientID { get; set; }
        [Required]
        public decimal AmountPaid { get; set; }
        [Required]
        public DateTime? PaymentDate { get; set; }
        [Required]
        public string PaymentMethod { get; set; } = string.Empty;
        //Navigation
        public Job? Job { get; set; }
        public Client? Client { get; set; }
    }
}
