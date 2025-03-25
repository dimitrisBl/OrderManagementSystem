namespace OrderManagementSystem.Service;

using SQLite;
using System.Diagnostics;

using OrderManagementSystem.Model;
using System.Diagnostics.CodeAnalysis;
using OrderManagementSystem.Interfaces;
using OrderManagementSystem.Database;

public class LocalDbService
{
    // Local DB Name
    private const string DB_NAME = "order_management_app_local_db.db3";

    [AllowNull]
    private static SQLiteAsyncConnection _connection;

    private static readonly LocalDbRepository<Car> _carsService = new();
    private static readonly LocalDbRepository<House> _housesService = new();
    private static readonly LocalDbRepository<Customer> _customersService = new();
    private static readonly LocalDbRepository<Employee> _employeesService = new();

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

    public static LocalDbRepository<Car> CarsService => _carsService;
    public static LocalDbRepository<House> HousesService => _housesService;
    public static LocalDbRepository<Customer> CustomersService => _customersService;
    public static LocalDbRepository<Employee> EmployeesService => _employeesService;

    public static async Task<Customer> GetCustomer(int customerID)  
        => await CustomersService.GetById(customerID);

    public static async Task<List<ICustomerItem>> GetCustomerItems(int customerID)
    {
        // GET Customer ITEMS
        List<Car> cars = await CarsService.GetFiltered($"CUSTOMER_ID = '{customerID}'");
        List<House> houses = await HousesService.GetFiltered($"CUSTOMER_ID = '{customerID}'");

        List<ICustomerItem> allItems = new List<ICustomerItem>();

        if (cars != null)
            allItems.AddRange(cars);

        if (houses != null)
            allItems.AddRange(houses);

        return allItems;
    }


}
