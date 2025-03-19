namespace OrderManagementSystem.Service;

using SQLite;
using System.Diagnostics;

using OrderManagementSystem.Model;
using System.Diagnostics.CodeAnalysis;
using OrderManagementSystem.Interfaces;

/// <summary>
/// Local Database Manager
/// </summary>
public class DatabaseInitializer
{
    // Local DB Name
    private const string DB_NAME = "order_management_app_local_db.db3";

    [AllowNull]
    private static SQLiteAsyncConnection _connection;

    private static readonly LocalDbService<Car> _carsService = new();
    private static readonly LocalDbService<House> _housesService = new();
    private static readonly LocalDbService<Customer> _customersService = new();
    private static readonly LocalDbService<Employee> _employeesService = new();

    public  static  SQLiteAsyncConnection Connection
    {
        get
        {
            if (_connection == null)
            {
                var dbPath = Path.Combine(FileSystem.AppDataDirectory, DB_NAME);
                _connection = new SQLiteAsyncConnection(dbPath);
            }
            return _connection;
        }
    }

    public static async Task InitializeLocalDatabase() 
    {
        try
        {
            await Connection.CreateTableAsync<Car>();
            await Connection.CreateTableAsync<House>();
            await Connection.CreateTableAsync<Customer>();
            await Connection.CreateTableAsync<Employee>();
        }
        catch (Exception ex)
        {
            Debug.Print($"Error initializing database: {ex.Message}");
        }
    }

    public static LocalDbService<Car> CarsService => _carsService;
    public static LocalDbService<House> HousesService => _housesService;
    public static LocalDbService<Customer> CustomersService => _customersService;
    public static LocalDbService<Employee> EmployeesService => _employeesService;

    public static async Task AddItem(ICustomerItem item) => await item.Add();
    public static async Task RemoveItem(ICustomerItem item) => await item.Remove();
    public static async Task UpdateItem(ICustomerItem item) => await item.Update();

    public static async Task AddPerson(IPerson person) => await person.Add();
    public static async Task RemovePerson(IPerson person) => await person.Remove();
    public static async Task UpdatePerson(IPerson person) => await person.Update();
    public static async Task<Customer> GetCustomer(int customerID)  
        => await CustomersService.GetById(customerID);

    public static async Task<List<ICustomerItem>> GetCustomerItems(int customerID)
    {
        // GET Customer ITEMS
        List<Car> cars =  await CarsService.GetFiltered($"CUSTOMER_ID = '{customerID}'");
        List<House> houses = await HousesService.GetFiltered($"CUSTOMER_ID = '{customerID}'");

        List<ICustomerItem> allItems = new List<ICustomerItem>();

        if (cars != null)
            allItems.AddRange(cars);

        if (houses != null)
            allItems.AddRange(houses);

        return allItems;
    }


}
