namespace OrderManagementSystem.Model;

using SQLite;
using ColumnAttribute = SQLite.ColumnAttribute;
using TableAttribute = SQLite.TableAttribute;

using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations.Schema;

using OrderManagementSystem.Interfaces;
using System.Threading.Tasks;
using OrderManagementSystem.Service;

[Table("HOUSES")]
public class House : IEntity, ICustomerItem
{
    [AllowNull]
    private int _id;

    [AllowNull]
    private int _customerId;

    [AllowNull]
    private int _floor;

    [AllowNull]
    private string _remarks;

    [AllowNull]
    private string _address;

    [AllowNull]
    private double _squareMeters;

    public House() {}

    public House(int customerId, int floor, string remarks,string address, string addressRemarks, double squareMeters)
    {
        _customerId = customerId; _floor = floor;
        _remarks = remarks; _address = address; _squareMeters = squareMeters;
    }

    [PrimaryKey]
    [AutoIncrement]
    [Column("ID")]
    public int Id
    { get { return _id; } set { _id = value; } }

    [ForeignKey(nameof(Customer))]
    [Column("CUSTOMER_ID")]
    public int CustomerId
    { get { return _customerId; } set { _customerId = value; } }

    [Column("FLOOR")]
    public int Floor
    { get { return _floor; } set { _floor = value; } }

    [Column("REMARKS")]
    public string Remarks
    { get { return _remarks; } set { _remarks = value; } }

    [Column("ADDRESS")]
    public string Addess
    { get { return _address; } set { _address = value; } }

    [Column("SQUAREMETERS")]
    public double SquareMeters
    {  get { return _squareMeters; } set { _squareMeters = value; } }
    // Sync status (to track sync state with MySQL)
    [Column("SYNC_STATUS")]
    public string SyncStatus { get; set; } = "Pending";  // Possible values: "Pending", "Synced"
    [Ignore]
    public string Image 
    { get => "house.png"; }

    public string SyncAction { get; set; } // New field to store action (INSERT, UPDATE, DELETE)
    public async Task Add() => 
        await DatabaseInitializer.HousesService.AddItem(this);
    public async Task Remove() => 
        await DatabaseInitializer.HousesService.RemoveItem(this);
    public async Task Update() => 
        await DatabaseInitializer.HousesService.UpdateItem(this);
}
