namespace OrderManagementSystem.Model;


using OrderManagementSystem.Interfaces;


public static class CustomerItemFactory
{
    public static ICustomerItem GetCustomerItem(CustomerItemType itemType,int customerID)
    {
        ICustomerItem Item = null;

        switch (itemType)
        {
            case CustomerItemType.CAR:
                Item = new Car(customerID); break;

            case CustomerItemType.HOUSE:
                Item = new House(customerID); break;
        }

        return Item;
    }


    public static CustomerItemType GetItemTypeByName(string type) 
        => GetTypesOfItems().Find(t => t.ToString().Equals(type.ToUpper()));

    public static List<CustomerItemType> GetTypesOfItems() => 
        Enum.GetValues(typeof(CustomerItemType)).OfType<CustomerItemType>().ToList();

}


public enum CustomerItemType
{ 
    CAR,
    HOUSE
}
    
