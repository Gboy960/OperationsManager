using GoshawOperationsManager.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GoshawOperationsManager.ViewModels
{
    public class PaymentPageViewModel
    {
        public Payment NewPayment { get; set; } = new();
        public List<Payment> Payments { get; set; } = new();

        public List<SelectListItem> Jobs { get; set; } = new();
        public List<SelectListItem> Clients { get; set; } = new();
    }
}
