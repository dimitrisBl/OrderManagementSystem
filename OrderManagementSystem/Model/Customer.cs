namespace OrderManagementSystem.Model;

using SQLite;
using ColumnAttribute = SQLite.ColumnAttribute;
using TableAttribute = SQLite.TableAttribute;

using OrderManagementSystem.Service;
using OrderManagementSystem.Interfaces;
using System.Diagnostics.CodeAnalysis;

[Table("CUSTOMERS")]
public class Customer : IPerson
{
    [AllowNull]
    private int _id;

    [AllowNull]
    private string _name;

    [AllowNull]
    private string _lastName;

    [AllowNull]
    private string _mobile;

    [AllowNull]
    private string _city;

    [AllowNull]
    private string _address;

    [AllowNull]
    private string _email;

    [AllowNull]
    private string _remarks;

    // Public parameterless constructor
    public Customer() { }

    public Customer(string name, string lastName, string mobile, string city, string address, string email,string remarks, string syncStatus)
    {
        Name = name; LastName = lastName; Mobile = mobile;
        City = city; Address = address;  Email = email; Remarks = remarks; SyncStatus = syncStatus;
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

    public async Task Add() =>
        await DatabaseInitializer.CustomersService.AddItem(this);
    public async Task Remove() =>
        await DatabaseInitializer.CustomersService.RemoveItem(this);
    public async Task Update() =>
        await DatabaseInitializer.CustomersService.UpdateItem(this);
}
