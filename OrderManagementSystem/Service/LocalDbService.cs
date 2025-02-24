namespace OrderManagementSystem.Service;

using SQLite;

using System.Diagnostics;
using OrderManagementSystem.Interfaces;

public class LocalDbService<T> : ILocalDbService where T : class, IEntity, new()
{
    private readonly SQLiteAsyncConnection _connection;

    public LocalDbService()
    {
        _connection = DatabaseInitializer.Connection;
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
    public async Task<List<T>> GetPendingSyncItems()
    {
        return await _connection.Table<T>().Where(x => x.SyncStatus == "Pending").ToListAsync();
    }
    public async Task<List<T>> GetFiltered(string whereStatement)
    {
        var tableAttribute = Attribute.GetCustomAttribute(typeof(T), typeof(TableAttribute)) as TableAttribute;
        string tableName = tableAttribute?.Name ?? typeof(T).Name.ToUpperInvariant(); // Default to class name if attribute is missing

        string query = $"SELECT * FROM {tableName} WHERE {whereStatement}";
        try
        {
            return await _connection.QueryAsync<T>(query);
        }catch(Exception ex)
        {
            Debug.Print("Error on GetFitlered: " + ex.Message);
            return new List<T>();
        }

    }
}
