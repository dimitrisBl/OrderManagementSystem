using OrderManagementSystem.ViewModel;

namespace OrderManagementSystem;

public partial class AddCustomerPage : ContentPage
{
	public AddCustomerPage(AddCustomerPageViewModel viewBinding)
	{
		InitializeComponent();
        BindingContext	 = viewBinding;
	}
}