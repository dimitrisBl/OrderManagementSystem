using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using OrderManagementSystem.Model;
using OrderManagementSystem.Service;

namespace OrderManagementSystem.ViewModel;

public partial class AddCustomerPageViewModel : ObservableObject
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

    public AddCustomerPageViewModel(LocalDbService<Customer> service)
    {
        _service = service;
    }

    [RelayCommand]
    public async Task AddCustomer() 
    {
        Debug.Print("CustomersPage SaveButtonClicked executed...");

        // TODO input validation        
       await _service.AddItem(new Customer(Name, LastName, Mobile, City, Address, Floor, AddressRemarks, Email, Remarks));

    }




}
