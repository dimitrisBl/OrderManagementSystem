namespace OrderManagementSystem.Model;

using SQLite;
using ColumnAttribute = SQLite.ColumnAttribute;
using TableAttribute = SQLite.TableAttribute;

using OrderManagementSystem.Interfaces;

[Table("CUSTOMERS")]
public class Customer : IEntity
{
    private int _id;
    private string _name;
    private string _lastName;
    private string _mobile;
    private string _city;
    private string _address;
    private string _email;
    private string _remarks;
   
  
    // Public parameterless constructor
    public Customer() { }

    public Customer(string name, string lastName, string mobile, string city, string address, string email,string remarks)
    {
        Name = name; LastName = lastName; Mobile = mobile;
        City = city; Address = address;  Email = email; Remarks = remarks;
    }

    [PrimaryKey]
    [AutoIncrement]
    [Column("ID")]
    public int Id 
    { get { return _id; } set { _id = value; } }

    [Column("NAME")]
    public string Name 
    { get { return _name; } set { _name = value; } }

    [Column("LASTNAME")]
    public string LastName 
    { get { return _lastName; } set { _lastName = value; } }

    [Column("MOBILE")]
    public string Mobile 
    { get { return _mobile; } set { _mobile = value; } }

    [Column("CITY")]
    public string City
    { get { return _city; } set { _city = value; } }

    [Column("ADDRESS")]
    public string Address
    { get { return _address; } set { _address = value; } }

    [Column("EMAIL")]
    public string Email
    { get { return _email; } set { _email = value; } }

    [Column("REMARKS")]
    public string Remarks
    { get { return _remarks; } set { _remarks = value; } }

    // Sync status (to track sync state with MySQL)
    [Column("SYNC_STATUS")]
    public string SyncStatus { get; set; } = "Pending";  // Possible values: "Pending", "Synced"

    // Public parameterless constructor
    public Customer()
    {
    }

    public Customer(string name, string lastName, string mobile, string city, string address, string addressRemarks, string email,string description,string syncStatus)
    {
        Name = name; LastName = lastName; Mobile = mobile; City = city;
        Address = address; AddressRemarks = addressRemarks; Email = email; Remarks = description; SyncStatus = syncStatus;
    }

}
