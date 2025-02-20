namespace OrderManagementSystem.Model;

using SQLite;
using ColumnAttribute = SQLite.ColumnAttribute;
using TableAttribute = SQLite.TableAttribute;

using OrderManagementSystem.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using OrderManagementSystem.Service;



[Table("CARS")]
public class Car : ICustomerItem
{
    [AllowNull]
    private int _id;

    [AllowNull]
    private int _customerId;

    [AllowNull]
    private string _remarks;

    [AllowNull]
    private string _brandName;

    // TODO: Extra Properties

    public Car() {}

    public Car(int customerId) {
        _customerId = customerId;
    }

    public Car(int customerId, string brand, string remarks) {
        _customerId = customerId;
        _brandName = brand; _remarks = remarks;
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

    [Column("BRANDNAME")]
    public string BrandName
    { get { return _brandName; } set { _brandName = value; } }

    [Column("REMARKS")]
    public string Remarks
    { get { return _remarks; } set { _remarks = value; } }
    
    [Ignore]
    public string Image
    { get => "car.png"; }

    public async Task Add() => 
        await DatabaseInitializer.CarsService.AddItem(this);
    public async Task Remove() => 
        await DatabaseInitializer.CarsService.RemoveItem(this);
    public async Task Update() => 
        await DatabaseInitializer.CarsService.UpdateItem(this);

}


