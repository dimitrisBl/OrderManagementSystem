namespace OrderManagementSystem.ViewModel;

using System.Collections.Generic;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;

using OrderManagementSystem.Model;
using OrderManagementSystem.Service;
using OrderManagementSystem.Interfaces;
using OrderManagementSystem.Validation;


public partial class EmployeesViewModel : ObservableObject, IQueryAttributable
{

    private ValidatableObject<string> name = new();
    private ValidatableObject<string> lastName = new();
    private ValidatableObject<string> mobile = new();    
    private ValidatableObject<string> email = new();
    private ValidatableObject<string> salary = new();

    [AllowNull]
    private string salaryMethod;

    [AllowNull]
    private string remarks;

    private Employee employee;
    private bool employeeIsEditing;

    [AllowNull]
    private ObservableCollection<Employee> employees;

    [AllowNull]
    private readonly List<string> employeeSalaryMethods;

    public EmployeesViewModel()  {
        employeeIsEditing = false;
        employee = (Employee)PersonFactory.GetPerson(PersonType.EMPLOYEE);
    }

    public EmployeesViewModel(ValidationService validation) {
        employeeIsEditing = false;
        employee = (Employee)PersonFactory.GetPerson(PersonType.EMPLOYEE);
        employeeSalaryMethods = EmployeeSalaryMethod.GetSalaryMethodsNames();
        validation.EmployeeValidationRules(Name, lastName, mobile, email, salary);
    }

    public async Task LoadEmployees(){
        Employees = new ObservableCollection<Employee>
        (await DatabaseInitializer.EmployeesService.GetAll());
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)  {
        if (query.Count() > 0) {

            // Retrieve the value of "EmployeeIsEditing" parameter
            employeeIsEditing = (bool)query["EmployeeIsEditing"];

            if (employeeIsEditing) {
                employee = (Employee)query["Employee"];
                Name.Value = employee.Name;
                lastName.Value = employee.LastName;
                mobile.Value = employee.Mobile;
                email.Value = employee.Email;
                Remarks = employee.Remarks;
                Salary.Value = employee.Salary.ToString();
            }

        }
    }


    [RelayCommand]
    public async Task NavigationToAddEmployee() => 
        await Shell.Current.GoToAsync(nameof(EmployeeDetailsPage));


    [RelayCommand]
    public async Task NavigationToEditEmployee(Employee employee) {
        Dictionary<string, object> navigationParams = new Dictionary
        <string, object>() { {"Employee", employee}, {"EmployeeIsEditing", true}};
        await Shell.Current.GoToAsync(nameof(EmployeeDetailsPage), navigationParams);
    }


    [RelayCommand]
    public async Task SaveEmployee()  {

        if (!ValidateInputs()) return;

        employee.Name = Name.Value;
        employee.LastName = LastName.Value;
        employee.Email = Email.Value;
        employee.Mobile = Mobile.Value;
        employee.Remarks = Remarks;
        employee.Salary = Salary.Value;
        employee.SalaryMethod = salaryMethod;

        if (employeeIsEditing){
            await DatabaseInitializer.EmployeesService.UpdateItem(employee);
        }
        else{
            await DatabaseInitializer.EmployeesService.AddItem(employee);
        }

        await Shell.Current.GoToAsync("..");
    }


    [RelayCommand]
    public async Task DeleteEmployee(Employee employee){
        if (employee == null) return;
        await DatabaseInitializer.EmployeesService.RemoveItem(employee);
        Employees.Remove(employee);
    }


    private bool ValidateInputs() {
        return Name.Validate() & LastName.Validate()
        & Mobile.Validate() & Email.Validate() & Salary.Validate();
    }


    public ValidatableObject<string> Name
    { get => name; set => SetProperty(ref name, value); }

    public ValidatableObject<string> LastName
    { get => lastName; set => SetProperty(ref lastName, value); }

    public ValidatableObject<string> Mobile
    { get => mobile; set => SetProperty(ref mobile, value); }

    public ValidatableObject<string> Email
    { get => email; set => SetProperty(ref email, value); }

    public ValidatableObject<string> Salary
    { get => salary; set => SetProperty(ref salary, value); }

    public string SalaryMethod
    { get => salaryMethod; set => SetProperty(ref salaryMethod, value); }

    public string Remarks
    { get => remarks; set => SetProperty(ref remarks, value); }

    public ObservableCollection<Employee> Employees 
    { get => employees; set => SetProperty(ref employees, value); }

    public List<string> EmployeeSalaryMethods
        => employeeSalaryMethods;

    public bool EmployeeIsEditing
    { get => employeeIsEditing; }

    public Employee Employee
    { get => employee; }
}
