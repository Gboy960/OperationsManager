using GoshawOperationsManager_MVC.Models;
//using GoshawOperationsManager_MVC.Models.ViewModel;

namespace GoshawOperationsManager_MVC.ViewModel
{
    public class ClientPageViewModel
    {
        public Client NewClient { get; set; } = new();
        public List<Client> Clients { get; set; } = new();
    }
}




