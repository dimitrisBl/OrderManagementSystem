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

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        ((CustomerItemViewModel)BindingContext).
            Initialize(CustomerItemsTypesPicker, ItemFieldsScrollView);             
    }

}