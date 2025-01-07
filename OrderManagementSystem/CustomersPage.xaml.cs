using CommunityToolkit.Mvvm.Input;
using OrderManagementSystem.Model;
using OrderManagementSystem.ViewModel;

namespace OrderManagementSystem;

public partial class CustomersPage : ContentPage
{
    private readonly CustomersPageViewModel _viewModel;
    public CustomersPage(CustomersPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCustomersAsync();
    }
}