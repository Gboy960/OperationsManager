using System.ComponentModel.DataAnnotations;

namespace GoshawOperationsManager_MVC.Models
{
    public class Inventory
    {
        public int InventoryID { get; set; } //Primary Key
        public int Quantity { get; set; }
        public string Item_Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        [DataType(DataType.Date)]
        public DateTime? Date_Added { get; set; }

    }
}
