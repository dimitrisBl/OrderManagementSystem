

using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagementSystem.Model;
using OrderManagementSystem.Service;
using OrderManagementSystem.Validation;

namespace OrderManagementSystem.ViewModel;

public partial class CustomersViewModel : ObservableObject
{

    [ObservableProperty]
    private ValidatableObject<string> _name = new();

    [ObservableProperty]
    private ValidatableObject<string> _lastName = new();

    [ObservableProperty]
    private ValidatableObject<string> _mobile = new();

    [ObservableProperty]
    private ValidatableObject<string> _city = new();

    [ObservableProperty]
    private ValidatableObject<string> _address = new();

    [ObservableProperty]
    private ValidatableObject<string> _email = new();

    [ObservableProperty]
    private string _remarks;

    [ObservableProperty]
    private string _addressRemarks;

    [ObservableProperty]
    private ObservableCollection<Customer> customers;


    private readonly LocalDbService<Customer> _service;


    public CustomersViewModel(LocalDbService<Customer> service,CustomerValidationService validation)
    {
        _service = service;
        //LoadCustomersAsync(); Bugg at ANDROID 15.0 API 35 (This function call is not needed)
        validation.InitializeValidationRules(Name, LastName, Mobile, City, Address, Email);
    }

    public async Task LoadCustomersAsync()
    {
        var customerList = await _service.GetAll(); // Await the asynchronous operation
        Customers = new ObservableCollection<Customer>(customerList); // Convert to ObservableCollection
    }

    [RelayCommand]
    public async Task AddCustomer()
    {
        if (!ValidateInputs()) return;

        await _service.AddItem(new Customer(
          Name.Value, LastName.Value, Mobile.Value, City.Value,
          Address.Value, AddressRemarks, Email.Value, Remarks));


        await Shell.Current.GoToAsync(".."); // Go Back
    }

    [RelayCommand]
    public async Task DeleteCustomerAsync(Customer customer)
    {
        if (customer == null) return;

       await _service.RemoveItem(customer); // Remove from database
        Customers.Remove(customer); // Update UI
    }


    [RelayCommand]
    async Task GoToAddCustomerPage()
    {
        Debug.Print("GoToAddCustomerPage Command executed...");
        await Shell.Current.GoToAsync(nameof(AddCustomerPage));
    }

    private bool ValidateInputs()
    {
        return Name.Validate() & LastName.Validate() & Mobile.Validate() &
               City.Validate() & Address.Validate() & Email.Validate();
    }

}
