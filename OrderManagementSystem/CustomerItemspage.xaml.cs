namespace OrderManagementSystem;

using OrderManagementSystem.ViewModel;

public partial class CustomerItemsPage : ContentPage
{
    
    public CustomerItemsPage(CustomerItemsViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await ((CustomerItemsViewModel)BindingContext).LoadCustomerItems();
    }

}