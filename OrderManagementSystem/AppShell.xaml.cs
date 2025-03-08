using OrderManagementSystem.Model;

namespace OrderManagementSystem
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(AddCustomerPage), typeof(AddCustomerPage));
            Routing.RegisterRoute(nameof(CustomerItemsPage), typeof(CustomerItemsPage));
            Routing.RegisterRoute(nameof(CustomerItemPage), typeof(CustomerItemPage));
            Routing.RegisterRoute(nameof(EmployeeDetailsPage), typeof(EmployeeDetailsPage));
        }
    }
}
