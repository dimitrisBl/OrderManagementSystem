

using OrderManagementSystem.Interfaces;
namespace OrderManagementSystem.Validation;

public class RequiredRule<T> : IValidationRule<T>
{
    public string ValidationMessage { get; set; } = "This field is required.";

    public bool Check(T value)
    {
        if (value == null)
            return false;

        return !string.IsNullOrWhiteSpace(value.ToString());
    }
}
