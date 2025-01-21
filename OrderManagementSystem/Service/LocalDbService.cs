using System.Diagnostics;
using OrderManagementSystem.Interfaces;
using SQLite;


namespace OrderManagementSystem.Service;


public class LocalDbService<T> : ILocalDbService where T : class, IEntity, new()
{
    private const string DB_NAME = "order_management_app_local_db.db3";
    private readonly SQLiteAsyncConnection _connection;

    public LocalDbService()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, DB_NAME);
        _connection = new SQLiteAsyncConnection(dbPath);
    }


    // Ensures the database table exists
    public async Task InitializeDatabaseAsync()
    {
        try
        {
            await _connection.CreateTableAsync<T>();
        }
        catch (Exception ex)
        {
            Debug.Print($"Error initializing database: {ex.Message}");
        }
    }

    public async Task<List<T>> GetAll()
    {
        return await _connection.Table<T>().ToListAsync();
    }

    public async Task<T> GetById(int id)
    {
        return await _connection.FindAsync<T>(id);
    }

    public async Task AddItem(T item)
    {
        try
        {
            await _connection.InsertAsync(item);
        }catch(Exception ex)
        {
            Debug.Print(ex.Message);
        }
    }

    public async Task RemoveItem(T item)
    {
        try
        {
            await _connection.DeleteAsync(item);
        }
        catch (Exception ex)
        {
            Debug.Print($"Error removing item: {ex.Message}");
        }
    }
    public async Task UpdateItem(T item)
    {
        try
        {
            await _connection.UpdateAsync(item);
        }
        catch (Exception ex)
        {
            Debug.Print($"Error updating item: {ex.Message}");
        }
    }
    public async Task<List<T>> GetFiltered(string whereStatement)
    {
        string query = $"SELECT * FROM {typeof(T).Name.ToUpperInvariant()} WHERE {whereStatement}";
        return await _connection.QueryAsync<T>(query);
    }
}
