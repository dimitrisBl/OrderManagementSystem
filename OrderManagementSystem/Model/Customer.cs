using System.ComponentModel.DataAnnotations.Schema;
using OrderManagementSystem.Interfaces;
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

    [Column("FLOOR")]
    public string Floor { get; set; }

    [Column("ADDRESS_REMARKS")]
    public string AddressRemarks { get; set; }

    [Column("EMAIL")]
    public string Email { get; set; }

    [Column("REMARKS")]
    public string Remarks { get; set; }
    
    // Public parameterless constructor
    public Customer()
    {
    }

    public Customer(string name, string lastName, string mobile, string city, string address, string floor, string addressRemarks, string email,string description)
    {
        Name = name; LastName = lastName; Mobile = mobile; City = city;
        Address = address; Floor = floor;  AddressRemarks = addressRemarks; Email = email; Remarks = description;
    }


}
