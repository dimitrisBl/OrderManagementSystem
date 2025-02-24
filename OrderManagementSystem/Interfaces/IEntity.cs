namespace OrderManagementSystem.Interfaces;
public interface IEntity
{
    int Id { get; set; }

   string SyncStatus { get; set; }
}
