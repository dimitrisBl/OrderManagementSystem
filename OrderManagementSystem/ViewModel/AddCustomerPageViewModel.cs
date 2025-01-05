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
    private string _email;

    [ObservableProperty]
    private string _description;


    private CustomersService _service;

    public AddCustomerPageViewModel(CustomersService service)
    {
        _service = service;
    }

    [RelayCommand]
    public void AddCustomer() 
    {
        Debug.Print("CustomersPage SaveButtonClicked executed...");

        // TODO input validation        
        _service.AddCustomer(new Customer(_name, _lastName, _mobile, _city, _address, _email, _description));

    }




}
