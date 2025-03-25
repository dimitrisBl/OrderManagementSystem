namespace OrderManagementSystem.ViewModel;

using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.ComponentModel;

using OrderManagementSystem.Model;
using OrderManagementSystem.Service;
using OrderManagementSystem.Interfaces;


[QueryProperty(nameof(CustomerID), "CustomerID")]
public partial class CustomerItemViewModel : ObservableObject, IQueryAttributable
{
    [AllowNull] // QueryProperty Binding
    private int customerID;

    [AllowNull]
    private bool itemIsEditing;

    [AllowNull] 
    private ICustomerItem customerItem;
  
    private List<string> customerItemsTypes;

    [AllowNull]
    private string customerItemType;

    [AllowNull]
    private string itemImageName;

    [AllowNull]
    private ScrollView itemFieldsScrollView;

    public CustomerItemViewModel() {
        customerItemsTypes = CustomerItemFactory.GetItemTypesNames();
    }

    /// <summary>
    /// Overridden from IQueryAttributable.
    /// Executed during the initialization of 
    /// the ViewModel class, before the definition of the bindings
    /// </summary>
    /// <param name="query">Navigation parameters</param>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // Retrieve the value of "ItemIsEditing" parameter
        itemIsEditing = (bool)query["ItemIsEditing"];

        if (itemIsEditing)  {
            string customerItemJson = (string)query["CustomerItemJson"];
            string customerItemJsonType = (string)query["CustomerItemJsonType"];
            // Deserialize the ICustomerItem object that comes for editing
            customerItem = (ICustomerItem)EntitySerializer.Deserialize(customerItemJson, customerItemJsonType);
        }
    }

    [RelayCommand]
    public async Task SaveItem()
    {
        if (ItemIsEditing)
            await customerItem.Update(); // Update Item
        else
            await customerItem.Add(); // Add Item to Db

        // Return to the previous page
        await Shell.Current.GoToAsync("..");
    }

    public void Initialize(Picker picker, ScrollView scrollView)
    {
        if (picker.SelectedIndex==-1)
                picker.SelectedIndex = 0;

        itemFieldsScrollView = scrollView;
        InitSelectItemTypePicker(picker);
    }

    private void InitSelectItemTypePicker(Picker picker)
    {
        picker.SelectedIndexChanged -= Picker_OnSelectedIndexChanged;

        if (itemIsEditing){
            picker.IsEnabled = false; //Disable Item Type Picker
            picker.SelectedIndex = customerItemsTypes.FindIndex //Set Item Type
            (x => x.Equals(customerItem.GetType().Name.ToUpper()));
        }

        Picker_OnSelectedIndexChanged(picker, new EventArgs());
        
       picker.SelectedIndexChanged += Picker_OnSelectedIndexChanged;
    }

    private void Picker_OnSelectedIndexChanged(object? sender, EventArgs e)
    { 
        Picker picker = (Picker)sender;
        
        CustomerItemType type = CustomerItemFactory
             .GetTypesOfItems().ElementAt(picker.SelectedIndex);

        if (!itemIsEditing) // Instantiate a New ICustomerItem Object
            customerItem = CustomerItemFactory.GetCustomerItem(type, CustomerID);

        // Get CustomerItem Properties
        PropertyInfo[] myPropertyInfo = customerItem.GetType().GetProperties();

        AppendItemFieldsInScrollView(myPropertyInfo);
    }

    private void AppendItemFieldsInScrollView(PropertyInfo[] myPropertyInfo)
    {

        VerticalStackLayout verticalStack = GetVerticalLayout();

        for (int i = 0; i < myPropertyInfo.Length; i++)
        {
            if (myPropertyInfo[i].Name.Equals("Image")){   // Set Item Image
                ItemImageName = myPropertyInfo[i].GetValue(customerItem).ToString();
            }
            else if (!myPropertyInfo[i].Name.Contains("Id"))  { // Skip Id/CustomerId fields

                VerticalStackLayout inner = new VerticalStackLayout();

                // Initialize Entry
                Entry entry = InitializeEntry(myPropertyInfo[i]);
       
                // Initialize Label
                Label label = GetLabel(myPropertyInfo[i].Name + ": ", Colors.Black, 16);

                // Add Components to inner VerticalStack 
                inner.Children.Add(label);
                inner.Children.Add(entry);
                
                verticalStack.Children.Add(inner);
            }
        }

        itemFieldsScrollView.Content = verticalStack;
    }


    private Entry InitializeEntry(PropertyInfo property)
    {
        Entry entry = GetEntry("Enter " + property.Name, 16);

        if (ItemIsEditing) // Set Entry Value
             entry.Text = property.GetValue(customerItem).ToString();
  
        // Initialize Entry Binding
        Binding entryBinding = new Binding(property.Name, source: customerItem);

        // Connect Entry with the corresponding property of the customerItem
        entry.SetBinding(Entry.TextProperty, entryBinding);

        return entry;
    }


    private Label GetLabel(string text, Color color, int fontSize) => 
        new Label() { FontSize = 16, TextColor = color, Text = text };
 
    private Entry GetEntry(string placeholder, int fontSize) => 
        new Entry() { FontSize = fontSize, Placeholder = placeholder };

    private VerticalStackLayout GetVerticalLayout() => 
        new VerticalStackLayout(){Padding = 20,Spacing = 15, VerticalOptions = LayoutOptions.Fill};
 

    public int CustomerID
    { get => customerID; set => customerID = value; }

    public bool ItemIsEditing
    { get => itemIsEditing; set => itemIsEditing = value; }

    public string ItemImageName // Bindable Property (UI)
    { get => itemImageName; set => SetProperty(ref itemImageName, value); }

    //public List<string> CustomerItemsTypes // Bindable Property (UI)
    //{ get => customerItemsTypes; set => SetProperty(ref customerItemsTypes, value); }

    public string CustomerItemType
    { get => customerItemType; set => SetProperty(ref customerItemType, value); }

    public List<string> CustomerItemsTypes => customerItemsTypes;
}
