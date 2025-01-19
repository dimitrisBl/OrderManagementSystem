using System.Diagnostics;
using OrderManagementSystem.ViewModel;

namespace OrderManagementSystem;

public partial class CustomersPage : ContentPage
{
    private readonly CustomersViewModel _viewModel;

    public CustomersPage(CustomersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await _viewModel.LoadCustomersAsync();
        }
        catch (Exception ex)
        {
            Debug.Print($"Error loading customers: {ex.Message}");
        }
    }


    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
    }




}