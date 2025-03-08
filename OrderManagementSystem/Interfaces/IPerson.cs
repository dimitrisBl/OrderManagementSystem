namespace OrderManagementSystem.Interfaces;

public interface IPerson : IEntity
{
    string Name { get; set; }
    string LastName { get; set; }

    string Mobile { get; set; }

    string Remarks { get; set; }

    string Email { get; set; }

}
