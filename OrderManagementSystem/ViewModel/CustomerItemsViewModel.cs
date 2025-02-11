namespace OrderManagementSystem.ViewModel;

using OrderManagementSystem.Model;
using OrderManagementSystem.Interfaces;

using CommunityToolkit.Mvvm.Input;
using OrderManagementSystem.Service;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;

[QueryProperty(nameof(Customer), "Customer")]
public partial class CustomerItemsViewModel : ObservableObject
{
    [AllowNull] // Query Property Binding
    public Customer Customer { get; set; } = null; 

    private ObservableCollection<ICustomerItem> customerItems = new();

    public CustomerItemsViewModel()  { }

    public async Task LoadCustomerItems()
    {   //// GET Customer Items 
        CustomerItems = new ObservableCollection<ICustomerItem>
        (await DatabaseInitializer.GetCustomerItems(Customer.Id));
    }

    [RelayCommand]
    public async Task AddItem()
    {
            // TODO: Add New Item Page ... 
            // TODO: Update Item Page  ...
        ICustomerItem car = new Car(Customer.Id, "OPEL", "KAI GAMW TA AMAKSIA");
        ICustomerItem house = new House(Customer.Id, 1, "sadasdas", "asdasdasd", "asdasdasdas", 12.5);
       
        await DatabaseInitializer.AddItem(car);
        await DatabaseInitializer.AddItem(house);

        // Update UI
        CustomerItems.Add(car); 
        CustomerItems.Add(house); 

    }

    [RelayCommand]
    public async Task RemoveItem(ICustomerItem item)
    {
        if (item != null)
        {
            await item.Remove(); // Remove From DB
            CustomerItems.Remove(item); // Update UI
        }
    }

    public ObservableCollection<ICustomerItem> CustomerItems
    { get => customerItems; set => SetProperty(ref customerItems, value); }

}
