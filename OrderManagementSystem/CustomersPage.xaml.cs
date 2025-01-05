using OrderManagementSystem.ViewModel;

namespace OrderManagementSystem;

public partial class CustomersPage : ContentPage
{
	public CustomersPage(CustomersPageViewModel viewBinding)
	{
		InitializeComponent();
		BindingContext = viewBinding;
	}
}