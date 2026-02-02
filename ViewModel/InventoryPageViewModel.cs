using GoshawOperationsManager_MVC.Models;

namespace GoshawOperationsManager_MVC.ViewModel
{
    public class InventoryPageViewModel
    {
        public Inventory NewItem { get; set; } = new();
        public List<Inventory> Items { get; set; } = new();
    }
}
