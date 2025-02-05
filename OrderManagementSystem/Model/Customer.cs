
using OrderManagementSystem.Interfaces;
using OrderManagementSystem.ViewModel;
using SQLite;
using ColumnAttribute = SQLite.ColumnAttribute;
using TableAttribute = SQLite.TableAttribute;

namespace OrderManagementSystem.Model;

[Table("CUSTOMERS")]
public class Customer : IEntity
{
    [PrimaryKey]
    [AutoIncrement]
    [Column("id")]
    public int Id { get; set; }

    [Column("NAME")]
    public string Name { get; set; }

    [Column("LASTNAME")]
    public string LastName { get; set; }

    [Column("MOBILE")]
    public string Mobile { get; set; }

    [Column("CITY")]
    public string City { get; set; }

    [Column("ADDRESS")]
    public string Address { get; set; }

    [Column("ADDRESS_REMARKS")]
    public string AddressRemarks { get; set; }

    [Column("EMAIL")]
    public string Email { get; set; }

    [Column("REMARKS")]
    public string Remarks { get; set; }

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
