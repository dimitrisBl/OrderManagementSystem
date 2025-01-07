

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagementSystem.Model;
using OrderManagementSystem.Service;

namespace OrderManagementSystem.ViewModel;

public partial class CustomersPageViewModel : ObservableObject
{

    private LocalDbService<Customer> _service;

    [ObservableProperty]
    private ObservableCollection<Customer> customers;

    public CustomersPageViewModel(LocalDbService<Customer> service)
    {
        _service = service;
        LoadCustomersAsync();
    }
    public async Task LoadCustomersAsync()
    {
        var customerList = await _service.GetAll(); // Await the asynchronous operation
        Customers = new ObservableCollection<Customer>(customerList); // Convert to ObservableCollection
    }


    public async Task DeleteCustomerAsync(Customer customer)
    {
        if (customer == null) return;

        await _service.RemoveItem(customer); // Remove from database
        Customers.Remove(customer); // Update UI
    }
}
