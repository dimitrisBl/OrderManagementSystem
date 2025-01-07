

using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagementSystem.Model;
using OrderManagementSystem.Service;

namespace OrderManagementSystem.ViewModel;

public partial class CustomersViewModel : ObservableObject
{

    [ObservableProperty]
    private string _name;

    [ObservableProperty]
    private string _lastName;

    [ObservableProperty]
    private string _mobile;

    [ObservableProperty]
    private string _city;

    [ObservableProperty]
    private string _address;

    [ObservableProperty]
    private string _floor;

    [ObservableProperty]
    private string _addressRemarks;

    [ObservableProperty]
    private string _email;

    [ObservableProperty]
    private string _remarks;


    private LocalDbService<Customer> _service;

    [ObservableProperty]
    private ObservableCollection<Customer> customers;

    public CustomersViewModel(LocalDbService<Customer> service)
    {
        _service = service;
        LoadCustomersAsync();
    }

    public async Task LoadCustomersAsync()
    {
        var customerList = await _service.GetAll(); // Await the asynchronous operation
        Customers = new ObservableCollection<Customer>(customerList); // Convert to ObservableCollection
    }

    [RelayCommand]
    public async Task AddCustomer()
    {
        Debug.Print("CustomersPage SaveButtonClicked executed...");
        // TODO input validation        
        await _service.AddItem(new Customer(_name, _lastName, _mobile, _city, _address, _floor, _addressRemarks, _email, _remarks));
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
}
