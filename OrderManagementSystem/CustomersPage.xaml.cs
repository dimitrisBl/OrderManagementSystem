using OrderManagementSystem.ViewModel;

namespace OrderManagementSystem;

public partial class CustomersPage : ContentPage
{
    public CustomersPage(CustomersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ((CustomersViewModel)BindingContext).LoadCustomersAsync();
    }

}