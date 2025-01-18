using System.ComponentModel.DataAnnotations;
using OrderManagementSystem.Model;
using OrderManagementSystem.ViewModel;

namespace OrderManagementSystem;

[QueryProperty(nameof(Customer), "Customer")]
public partial class AddCustomerPage : ContentPage
{
    [Required]
    private CustomersViewModel _viewModel;

    public Customer Customer { get; set; } = new Customer();// For Query Property Binding

    public AddCustomerPage(CustomersViewModel viewBinding)
    {
        InitializeComponent();
        _viewModel = viewBinding;
        BindingContext = _viewModel;
    }
    
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (Customer != null)
        {
            _viewModel.SelectedCustomer = Customer;
            _viewModel.IsEditing = true;
            _viewModel.ApplyCustomerData();
        }
        else
        {
            _viewModel.IsEditing = false;
            _viewModel.ApplyCustomerData(); // Clear fields
        }
    }

}