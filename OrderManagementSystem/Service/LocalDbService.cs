using System.Collections.Generic;
using System.Collections.ObjectModel;
using OrderManagementSystem.Interfaces;
using OrderManagementSystem.Model;
using SQLite;


namespace OrderManagementSystem.Service;

/// <summary>
///  Mock Class TODO LOCAL DB SERVICE CLASS
/// </summary>
public class LocalDbService<T> : ILocalDbService where T : class, IEntity, new()
{
    private const string DB_NAME = "order_management_app_local_db.db3";
    private readonly SQLiteAsyncConnection _connection;

    public LocalDbService()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, DB_NAME);
        _connection = new SQLiteAsyncConnection(dbPath);
        _ = _connection.CreateTableAsync<T>().ConfigureAwait(false); // Ensure table is created
    }
    public async Task<List<T>> GetAll()
    {
        return await _connection.Table<T>().ToListAsync();
    }

    public async Task AddItem(T item)
    {
        try
        {
            await _connection.InsertAsync(item);
        }catch(Exception ex)
        {

        }

    }

    public async Task RemoveItem(T item)
    {
        await _connection.DeleteAsync(item);
    }
    public async Task UpdateItem(T item)
    {
        await _connection.UpdateAsync(item);
    }
    public async Task<List<T>> GetFiltered(string whereStatement)
    {
        string query = $"SELECT * FROM {typeof(T).Name.ToUpperInvariant()} WHERE {whereStatement}";
        return await _connection.QueryAsync<T>(query);
    }
}
