namespace OrderManagementSystem.Model;

using SQLite;
using ColumnAttribute = SQLite.ColumnAttribute;
using TableAttribute = SQLite.TableAttribute;

using System.Diagnostics.CodeAnalysis;

using OrderManagementSystem.Service;
using OrderManagementSystem.Interfaces;

[Table("EMPLOYEES")]
public class Employee : IPerson
{

    [AllowNull]
    private int _id;

    private string _name;

    private string _lastName;

    private string _email;

    private string _mobile;

    private string _remarks;

    private string _salaryMethod;

    private string _salary;

    public Employee() {
        _salaryMethod = string.Empty;
        _name = string.Empty; _lastName = string.Empty;
        _email = string.Empty; _mobile = string.Empty;
        _salary = string.Empty; _remarks = string.Empty;   
    }

    public Employee(string name, string lastName,string email, string mobile, 
                    string remarks, string salary, string salaryMethod)
    {
        _name = name; _lastName = lastName; _email = email; _mobile = mobile;
        _remarks = remarks; _salary = salary; _salaryMethod = salaryMethod;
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

    [Column("EMAIL")]
    public string Email
    { get { return _email; } set { _email = value; } }

    [Column("MOBILE")]
    public string Mobile
    { get { return _mobile; } set { _mobile = value; } }

    [Column("REMARKS")]
    public string Remarks
    { get { return _remarks; } set { _remarks = value; } }

    [Column("SALARY")]
    public string Salary
    { get { return _salary; } set { _salary = value; } }


    [Column("SALARYMETHOD")]
    public string SalaryMethod
    { get { return _salaryMethod; } set { _salaryMethod = value; } }

    public SalaryMethod GetSalaryMethod() => 
        EmployeeSalaryMethod.GetSalaryMethodByName(SalaryMethod);

    public async Task Add() =>
     await DatabaseInitializer.EmployeesService.AddItem(this);
    public async Task Remove() =>
        await DatabaseInitializer.EmployeesService.RemoveItem(this);
    public async Task Update() =>
        await DatabaseInitializer.EmployeesService.UpdateItem(this);
}


