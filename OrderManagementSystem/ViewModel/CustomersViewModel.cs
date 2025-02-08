using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagementSystem.Interfaces;
using OrderManagementSystem.Model;
using OrderManagementSystem.Service;
using OrderManagementSystem.Validation;

namespace OrderManagementSystem.ViewModel;

[QueryProperty(nameof(Customer), "Customer")]
public partial class CustomersViewModel : ObservableObject
{
    private ValidatableObject<string> name = new();
    private ValidatableObject<string> lastName = new();
    private ValidatableObject<string> mobile = new();
    private ValidatableObject<string> city = new();
    private ValidatableObject<string> address = new();
    private ValidatableObject<string> email = new();
    private string remarks = string.Empty;
    private string addressRemarks = string.Empty;

    private bool isEditing;
    private Customer selectedCustomer;

    private readonly LocalDbService<Customer> dbservice;
    private readonly SyncService<Customer> syncService;
    private ObservableCollection<Customer> customers = new();

    public CustomersViewModel(LocalDbService<Customer> service, CustomerValidationService validation, SyncService<Customer> sync)
    {
        dbservice = service;
        syncService = sync;
        validation.InitializeValidationRules(Name, LastName, Mobile, City, Address, Email);
    }
    public async Task LoadCustomersAsync()
    {
        await dbservice.InitializeDatabaseAsync();
        var customerList = await dbservice.GetAll();
        Customers = new ObservableCollection<Customer>(customerList);
    }

    [RelayCommand]
    public async Task SaveCustomer()
    {
        if (!ValidateInputs()) return;

        Customer customer;

        if (IsEditing)
        {
            // Update existing customer
            SelectedCustomer.Name = Name.Value;
            SelectedCustomer.LastName = LastName.Value;
            SelectedCustomer.Mobile = Mobile.Value;
            SelectedCustomer.City = City.Value;
            SelectedCustomer.Address = Address.Value;
            SelectedCustomer.AddressRemarks = AddressRemarks;
            SelectedCustomer.Email = Email.Value;
            SelectedCustomer.Remarks = Remarks;

            customer = SelectedCustomer;
            await dbservice.UpdateItem(customer);
        }
        else
        {
            // Add New Customer
            customer = new Customer(
                Name.Value, LastName.Value, Mobile.Value, City.Value,
                Address.Value, AddressRemarks, Email.Value, Remarks, "Pending");

            await dbservice.AddItem(customer);
        }

        await Shell.Current.GoToAsync("..");

        // Sync only the saved customer
        if (customer != null)
        {
            customer.SyncStatus = "Synced"; // Assign after saving
            await SyncDataAsync(customer, IsEditing ? "UPDATE" : "INSERT");
        }
    }


    public async Task SyncDataAsync(Customer customer,string action)
    {
        try
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                Debug.WriteLine("No internet connection. Sync aborted.");
                return;
            }

            var syncService = App.Services.GetRequiredService<SyncService<Customer>>();

            if (syncService == null)
            {
                Debug.WriteLine("SyncService not found in DI container.");
                return;
            }

            bool success = await syncService.SyncSingleEntityAsync(customer, action);

            if (success)
            {
                customer.SyncStatus = "Synced";
                await dbservice.UpdateItem(customer);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error during data synchronization: {ex.Message}");
        }
    }

    [RelayCommand]
    public async Task DeleteCustomer(Customer customer)
    {
        if (customer == null) return;

        await dbservice.RemoveItem(customer);
        await syncService.SyncSingleEntityAsync(customer, "DELETE",customer.Id);
        Customers.Remove(customer);
    }

    [RelayCommand]
    public async Task GoToAddCustomerPage(Customer customer)
    {
        SelectedCustomer = customer;
        ApplyCustomerData();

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
    public ValidatableObject<string> Name { get => name; set => SetProperty(ref name, value); }
    public ValidatableObject<string> LastName { get => lastName; set => SetProperty(ref lastName, value); }
    public ValidatableObject<string> Mobile { get => mobile; set => SetProperty(ref mobile, value); }
    public ValidatableObject<string> City { get => city; set => SetProperty(ref city, value); }
    public ValidatableObject<string> Address { get => address; set => SetProperty(ref address, value); }
    public ValidatableObject<string> Email { get => email; set => SetProperty(ref email, value); }
    public string Remarks { get => remarks; set => SetProperty(ref remarks, value); }
    public string AddressRemarks { get => addressRemarks; set => SetProperty(ref addressRemarks, value); }
    public Customer SelectedCustomer { get => selectedCustomer; set => SetProperty(ref selectedCustomer, value); }
    public bool IsEditing { get => isEditing; set => SetProperty(ref isEditing, value); }
    public ObservableCollection<Customer> Customers { get => customers; set => SetProperty(ref customers, value); }
    #endregion
}
