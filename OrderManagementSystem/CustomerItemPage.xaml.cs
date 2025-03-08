using System.Reflection;
using OrderManagementSystem.ViewModel;

namespace OrderManagementSystem;

public partial class CustomerItemPage : ContentPage
{
	public CustomerItemPage(CustomerItemViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();

        ((CustomerItemViewModel)BindingContext).
        Initialize(CustomerItemsTypesPicker, ItemFieldsScrollView);
    }

}