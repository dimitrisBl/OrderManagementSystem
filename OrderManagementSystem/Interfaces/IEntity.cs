namespace OrderManagementSystem.Interfaces;
public interface IEntity
{
    int Id { get; set; }
    Task Add();
    Task Remove();
    Task Update();
}
