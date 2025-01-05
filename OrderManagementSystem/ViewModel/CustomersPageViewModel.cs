

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;


using OrderManagementSystem.Model;
using OrderManagementSystem.Service;

namespace OrderManagementSystem.ViewModel;

public partial class CustomersPageViewModel : ObservableObject
{

    private CustomersService _service;

    [ObservableProperty]
    private ObservableCollection<Customer> customers;

    public CustomersPageViewModel(CustomersService service)
    {
        _service = service;
        Customers = _service.GetCustomers();
    }





}
