
namespace OrderManagementSystem.Interfaces;

public interface ICustomerItem
{
    int CustomerId { get; set; }
    string  Image { get; }
    string Remarks { get; set; }

    Task Add();
    Task Remove();
    Task Update();
}
