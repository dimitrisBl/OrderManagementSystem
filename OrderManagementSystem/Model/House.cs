
using SQLite;
using ColumnAttribute = SQLite.ColumnAttribute;
using TableAttribute = SQLite.TableAttribute;

namespace OrderManagementSystem.Model;

using OrderManagementSystem.Interfaces;


[Table("HOUSES")]
public class House : IEntity
{
    private int _id;
    private string _floor;
    private string _remarks;
    private string _address;
    private double _squareMeters;

    public House(string floor, string remarsk,string address, string addressRemarks, double squareMeters)
    {
        _floor = floor; _remarks = remarsk;_address = address; _squareMeters = squareMeters;
    }


    [PrimaryKey]
    [AutoIncrement]
    [Column("ID")]
    public int Id
    { get { return _id; } set { _id = value; } }

    [Column("FLOOR")]
    public string Floor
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

}
