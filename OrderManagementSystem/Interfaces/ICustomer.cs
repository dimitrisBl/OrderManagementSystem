namespace OrderManagementSystem.Interfaces;

public interface ICustomer<T>
{
    void AddItem(T item);
    List<T> GetItems();
}
