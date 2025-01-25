namespace OrderManagementSystem;

using OrderManagementSystem.Model;
using OrderManagementSystem.ViewModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

[QueryProperty(nameof(Customer), "Customer")]
public partial class AddCustomerPage : ContentPage
{
    [Required]
    private CustomersViewModel _viewModel;

    [AllowNull]
    public Customer Customer { get; set; } = null; // For Query Property Binding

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
            SetPageFieldsValues();
            _viewModel.IsEditing = true;
            _viewModel.SelectedCustomer = Customer;
        }
    }

    private void SetPageFieldsValues()
    {
        _viewModel.Name.Value = Customer.Name;
        _viewModel.LastName.Value = Customer.LastName;
        _viewModel.Mobile.Value = Customer.Mobile;
        _viewModel.City.Value = Customer.City;
        _viewModel.Address.Value = Customer.Address;
        _viewModel.Email.Value = Customer.Email;
        _viewModel.Remarks = Customer.Remarks;
    }


}