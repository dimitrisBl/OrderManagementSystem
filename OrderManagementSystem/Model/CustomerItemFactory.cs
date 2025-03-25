namespace OrderManagementSystem.Model;

using OrderManagementSystem.Interfaces;

public static class CustomerItemFactory
{
    public static ICustomerItem GetCustomerItem(CustomerItemType itemType,int customerID)
    {
        switch (itemType)
        {
            case CustomerItemType.CAR:
                return new Car(customerID); 

            case CustomerItemType.HOUSE:
                return new House(customerID); 
        }
        return null;
    }


    public static CustomerItemType GetItemTypeByName(string type) 
        => GetTypesOfItems().Find(t => t.ToString().Equals(type.ToUpper()));

    public static List<CustomerItemType> GetTypesOfItems() => 
        Enum.GetValues(typeof(CustomerItemType)).OfType<CustomerItemType>().ToList();

    public static List<string> GetItemTypesNames() =>
                Enum.GetNames(typeof(CustomerItemType)).ToList();
   

}


public enum CustomerItemType
{ 
    CAR,
    HOUSE
}
    
