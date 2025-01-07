using OrderManagementSystem.ViewModel;

namespace OrderManagementSystem;

public partial class AddCustomerPage : ContentPage
{
	public AddCustomerPage(CustomersViewModel viewBinding)
	{
		InitializeComponent();
        BindingContext	 = viewBinding;
	}
}