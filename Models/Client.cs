using System.ComponentModel.DataAnnotations;
using GoshawOperationsManager.Models;
namespace GoshawOperationsManager_MVC.Models
{
    public class Client
    {
        [Key]
        public int ClientID { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        public string Full_Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        public string address { get; set; } = string.Empty;

        // Navigation property to Payments
        public ICollection<Payment>? Payments { get; set; }
        //public Job? Job { get; set; }
    }
}

