using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagementSystem.Model;

using OrderManagementSystem.Service;
using OrderManagementSystem.Validation;

namespace OrderManagementSystem.ViewModel;


[QueryProperty(nameof(Customer), "Customer")]
public partial class CustomersViewModel : ObservableObject
{

    private  ValidatableObject<string> name = new();
    private ValidatableObject<string> lastName = new();
    private ValidatableObject<string> mobile = new();
    private ValidatableObject<string> city = new();
    private ValidatableObject<string> address = new();
    private ValidatableObject<string> email = new();
    private string remarks = string.Empty;
    private string addressRemarks = string.Empty;


    private bool isEditing; // Indicates if the page is in edit mode
    private Customer selectedCustomer;

    private readonly LocalDbService<Customer> dbservice;
    private ObservableCollection<Customer> customers = new();
    
    public CustomersViewModel(LocalDbService<Customer> service, CustomerValidationService validation)
    {
        dbservice = service;
        validation.InitializeValidationRules(Name, LastName, Mobile, City, Address, Email);
    }

    //public async Task LoadCustomersAsync()
    //{
    //    //Task.Run(Customers = new ObservableCollection(await dbservice.GetAll()));

    //    //Task.Run(customerList = await dbservice.GetAll());

    //    var customerList = await dbservice.GetAll(); // Await the asynchronous operation
    //    customerList.Select(customer =>
    //    {
    //        customer.ParentViewModel = this; // Set the reference to the view model
    //        return customer;
    //    });
    //    Customers = new ObservableCollection<Customer>(customerList); // Convert to ObservableCollection      
    //}

    public async Task LoadCustomersAsync()
    {
        // Await the asynchronous operation
        List<Customer> customerList = await Task.Run(() => dbservice.GetAll());
        // Convert to ObservableCollection    
        Customers = new ObservableCollection<Customer>(customerList);   
    }


    [RelayCommand]
    public async Task SaveCustomer()
    {
        if (!ValidateInputs()) return;

        if (IsEditing)
        {
            SelectedCustomer.Name = Name.Value;
            SelectedCustomer.LastName = LastName.Value;
            SelectedCustomer.Mobile = Mobile.Value;
            SelectedCustomer.City = City.Value;
            SelectedCustomer.Address = Address.Value;
            SelectedCustomer.AddressRemarks = AddressRemarks;
            SelectedCustomer.Email = Email.Value;
            SelectedCustomer.Remarks = Remarks;

            await dbservice.UpdateItem(SelectedCustomer); // Update database
        }
        else
        {    // Add New Customer
            await dbservice.AddItem(new Customer(
                Name.Value, LastName.Value, Mobile.Value, City.Value,
                Address.Value, AddressRemarks, Email.Value, Remarks));
        }
        
        await Shell.Current.GoToAsync(".."); // Navigate back

    }


    [RelayCommand]
    public async Task DeleteCustomer(Customer customer)
    {
        if (customer == null) return;
    
        await dbservice.RemoveItem(customer); // Remove from database
        Customers.Remove(customer); // Update UI
    }


    [RelayCommand]
    public async Task GoToAddCustomerPage(Customer customer)
    {
        SelectedCustomer = customer; // Store the selected customer
        ApplyCustomerData();         // Populate the viewmodel fields

        var navigationParameters = new Dictionary<string, object>
        { { "Customer", SelectedCustomer } };

        await Shell.Current.GoToAsync(nameof(AddCustomerPage), navigationParameters);
    }


    public void ApplyCustomerData()
    {
        if (SelectedCustomer != null)
        {
            Name.Value = SelectedCustomer.Name;
            LastName.Value = SelectedCustomer.LastName;
            Mobile.Value = SelectedCustomer.Mobile;
            City.Value = SelectedCustomer.City;
            Address.Value = SelectedCustomer.Address;
            AddressRemarks = SelectedCustomer.AddressRemarks;
            Email.Value = SelectedCustomer.Email;
            Remarks = SelectedCustomer.Remarks;          
        }
    }

    private bool ValidateInputs()
    {
        return Name.Validate() & LastName.Validate() & Mobile.Validate()
               & City.Validate() & Address.Validate() & Email.Validate();
    }


    #region "Public Properties"
    public ValidatableObject<string> Name
    { get => name; set => SetProperty(ref name, value); }

    public ValidatableObject<string> LastName
    { get => lastName; set => SetProperty(ref lastName, value); }

    public ValidatableObject<string> Mobile
    { get => mobile; set => SetProperty(ref mobile, value); }

    public ValidatableObject<string> City
    { get => city; set => SetProperty(ref city, value); }

    public ValidatableObject<string> Address
    { get => address; set => SetProperty(ref address, value); }

    public ValidatableObject<string> Email
    { get => email; set => SetProperty(ref email, value); }

    public String Remarks
    { get => remarks; set => SetProperty(ref remarks, value); }

    public String AddressRemarks
    { get => addressRemarks; set => SetProperty(ref addressRemarks, value); }

    public Customer SelectedCustomer
    { get => selectedCustomer; set => SetProperty(ref selectedCustomer, value); }

    public bool IsEditing
    { get => isEditing; set => SetProperty(ref isEditing, value); }

    public ObservableCollection<Customer> Customers
    { get => customers; set => SetProperty(ref customers, value); }
    #endregion


}
