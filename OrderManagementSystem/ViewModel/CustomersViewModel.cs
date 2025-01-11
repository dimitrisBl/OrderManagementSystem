

using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagementSystem.Model;
using OrderManagementSystem.Service;
using OrderManagementSystem.Validation;

namespace OrderManagementSystem.ViewModel;
[QueryProperty(nameof(Customer), "Customer")]
public partial class CustomersViewModel : ObservableObject
{

    [ObservableProperty]
    private ValidatableObject<string> name = new();

    [ObservableProperty]
    private ValidatableObject<string> lastName = new();

    [ObservableProperty]
    private ValidatableObject<string> mobile = new();

    [ObservableProperty]
    private ValidatableObject<string> city = new();

    [ObservableProperty]
    private ValidatableObject<string> address = new();

    [ObservableProperty]
    private ValidatableObject<string> email = new();

    [ObservableProperty]
    private string remarks;

    [ObservableProperty]
    private string addressRemarks;

    [ObservableProperty]
    private Customer selectedCustomer;


    private readonly LocalDbService<Customer> _service;

    [ObservableProperty]
    private bool isEditing; // Indicates if the page is in edit mode


    [ObservableProperty]
    private ObservableCollection<Customer> customers;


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
    public async Task SaveCustomer()
    {
        if (!ValidateInputs()) return;

    

        if (IsEditing)
        {
            Debug.Print("Updating existing customer...");
            SelectedCustomer.Name = Name;
            SelectedCustomer.LastName = LastName;
            SelectedCustomer.Mobile = Mobile;
            SelectedCustomer.City = City;
            SelectedCustomer.Address = Address;
            SelectedCustomer.Floor = Floor;
            SelectedCustomer.AddressRemarks = AddressRemarks;
            SelectedCustomer.Email = Email;
            SelectedCustomer.Remarks = Remarks;

            await _service.UpdateItem(SelectedCustomer); // Update database
        }
        else // Add New Customer
        {
            await _service.AddItem(new Customer(
                Name.Value, LastName.Value, Mobile.Value, City.Value,
                Address.Value, AddressRemarks, Email.Value, Remarks));

           // Customers.Add(newCustomer);          // Update UI
        }

        await Shell.Current.GoToAsync(".."); // Navigate back

    }



    [RelayCommand]
    public async Task DeleteCustomer(Customer customer)
    {
        if (customer == null) return;

       await _service.RemoveItem(customer); // Remove from database
        Customers.Remove(customer); // Update UI
    }

    [RelayCommand]
    public async Task GoToAddCustomerPage(Customer customer)
    {
        Debug.Print("GoToAddCustomerPage Command executed...");

        SelectedCustomer = customer; // Store the selected customer
        ApplyCustomerData();         // Populate the viewmodel fields

        var navigationParameters = new Dictionary<string, object>
    {
        { "Customer", SelectedCustomer }
    };

        await Shell.Current.GoToAsync(nameof(AddCustomerPage), navigationParameters);
    }


    public void ApplyCustomerData()
    {
        if (SelectedCustomer != null)
        {
            Name = SelectedCustomer.Name;
            LastName = SelectedCustomer.LastName;
            Mobile = SelectedCustomer.Mobile;
            City = SelectedCustomer.City;
            Address = SelectedCustomer.Address;
            Floor = SelectedCustomer.Floor;
            AddressRemarks = SelectedCustomer.AddressRemarks;
            Email = SelectedCustomer.Email;
            Remarks = SelectedCustomer.Remarks;
        }
        else
        {
            // Reset fields for new customer creation
            Name = LastName = Mobile = City = Address = Floor = AddressRemarks = Email = Remarks = string.Empty;
        }
    }

    private bool ValidateInputs()
    {
        return Name.Validate() & LastName.Validate() & Mobile.Validate() &
               City.Validate() & Address.Validate() & Email.Validate();
    }

}
