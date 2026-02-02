using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace GoshawOperationsManager_MVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        [ForeignKey("Employee")]
        public int? EmployeeID { get; set; }

        public Employee? Employee { get; set; }
    }
}
