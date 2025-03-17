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
    private Customer customer;

    [AllowNull]
    private ObservableCollection<ICustomerItem> customerItems;

    public CustomerItemsViewModel(){}

    public async Task LoadCustomerItems()
    {
        CustomerItems = new ObservableCollection<ICustomerItem>
        (await DatabaseInitializer.GetCustomerItems(Customer.Id));
    }


    [RelayCommand]
    public async Task NavigationToAddItem()
    {
        Dictionary<string, object> navigationParams = new Dictionary
        <string, object>(){{"CustomerID", Customer.Id},{"ItemIsEditing", false}};
        await Shell.Current.GoToAsync(nameof(CustomerItemPage), navigationParams);
    }

    [RelayCommand]
    public async Task NavigationToEditItem(ICustomerItem item)
    {
        string itemType = item.GetType().ToString();
        string itemAsJson = EntitySerializer.Serialize(item);

        Dictionary<string, object> navigationParams = new Dictionary<string, object>()
        {  {"CustomerID", Customer.Id}, {"ItemIsEditing", true},
           {"CustomerItemJson", itemAsJson},{"CustomerItemJsonType", itemType}
        };

        await Shell.Current.GoToAsync(nameof(CustomerItemPage), navigationParams);
    }


    [RelayCommand]
    public async Task DeleteItem(ICustomerItem item)
    {
        if (item != null) {
            await item.Remove(); // Remove From DB
            CustomerItems.Remove(item); // Update UI
        }
    }

    public Customer Customer
    { get => customer; set => customer = value; }

    public ObservableCollection<ICustomerItem> CustomerItems // Bindable Property
    { get => customerItems; set => SetProperty(ref customerItems, value); }

}

public class CustomerItemTemplateSelector : DataTemplateSelector
{

    public DataTemplate carTemplate;
    public DataTemplate houseTemplate;


    public CustomerItemTemplateSelector()
    {
        carTemplate = new DataTemplate();
        houseTemplate = new DataTemplate();

    }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        if (item is Car)
            return CarTemplate;

        if (item is House)
            return HouseTemplate;

        return new DataTemplate();
    }

    public DataTemplate CarTemplate
    { get => carTemplate; set => carTemplate = value; }

    public DataTemplate HouseTemplate
    { get => houseTemplate; set => houseTemplate = value; }

}



