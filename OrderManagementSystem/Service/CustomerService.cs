using System.Collections.ObjectModel;
using OrderManagementSystem.Model;


namespace OrderManagementSystem.Service;

/// <summary>
///  Mock Class TODO LOCAL DB SERVICE CLASS
/// </summary>
public class CustomersService
{

    private ObservableCollection<Customer> _customers;

    public CustomersService()
    {  
        _customers = new ObservableCollection<Customer>();
    }

   public ObservableCollection<Customer> GetCustomers()
    {
        return _customers;
    }

    public void AddCustomer(Customer customer)
    {
        _customers.Add(customer);

    }

    public void RemoveCustomer(Customer customer)
    {
        if (_customers.Contains(customer))
        {
            _customers.Remove(customer);
        }
    }

}
