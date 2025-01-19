namespace OrderManagementSystem;

using OrderManagementSystem.ViewModel;



public partial class CustomerHousePage : ContentPage
{

    public CustomerHousePage(CustomerHouseViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }


    protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);
    }
}