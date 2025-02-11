using OrderManagementSystem.Interfaces;

namespace OrderManagementSystem.Model;

public class HouseCustomer : Customer, ICustomer<House>
{
    private List<House> houses;

    public HouseCustomer() { }

    public HouseCustomer(string name, string lastName, string mobile, string city, string address, string email, string description)
         : base(name, lastName, mobile, city, address, email, description,"")
    {
        houses = new List<House>();
    }

    public  void AddItem(House item)
    {
        houses.Add(item);
    }

    public List<House> GetItems()
    {
        return houses;
    }
}
