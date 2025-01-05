namespace OrderManagementSystem.Model;

/// <summary>
///  TODO SQLite Table Class (Entity Class)
/// </summary>
public class Customer
{
    // TODO WITH SQLite
    //public int Id { get; set; }
    public string _name { get; set; }
    public string _lastName { get; set; }
    public string _mobile { get; set; }
    public string _city { get; set; }
    public string _address { get; set; }
    public string _email { get; set; }
    public string _description { get; set; } // giati na exei perigrafh ston Customer ??


    public Customer(string name, string lastName, string mobile, string city, string address, string email,string description)
    {
        _name = name;  _lastName = lastName; _mobile = mobile; _city = city;
        _address = address; _email = email; _description = description;
    }


}
