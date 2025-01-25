using OrderManagementSystem.Model;

namespace OrderManagementSystem
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(AddCustomerPage), typeof(AddCustomerPage));
            Routing.RegisterRoute(nameof(CustomerHousePage), typeof(CustomerHousePage));
        }
    }
}
