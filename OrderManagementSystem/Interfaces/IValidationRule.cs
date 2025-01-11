namespace OrderManagementSystem.Interfaces;

public interface IValidationRule<T>
{
   
    bool Check(T value);  // Used to perform the required validation
    string ValidationMessage { get; set; }

}
