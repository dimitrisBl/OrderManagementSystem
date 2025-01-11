

using OrderManagementSystem.Validation;

namespace OrderManagementSystem.Service;

public class CustomerValidationService
{
    public  void InitializeValidationRules(ValidatableObject<string> name, ValidatableObject<string> lastName, ValidatableObject<string> mobile,
                                           ValidatableObject<string> city, ValidatableObject<string> address, ValidatableObject<string> email)
    {
        // Name validations
        name.Validations.Add(new RequiredRule<string> { ValidationMessage = "Name is required." });
        name.Validations.Add(new RegexRule(@"^[a-zA-ZΑ-Ωα-ω ]+$", "Name must contain only letters and spaces."));
        name.Validations.Add(new RegexRule(@"^[a-zA-ZΑ-Ωα-ω ]{2,20}$", "Name must be between 2 and 20 characters and contain only letters and spaces."));

        // LastName validations
        lastName.Validations.Add(new RequiredRule<string> { ValidationMessage = "LastName is required." });
        lastName.Validations.Add(new RegexRule(@"^[a-zA-ZΑ-Ωα-ω ]+$", "LastName must contain only letters and spaces."));
        lastName.Validations.Add(new RegexRule(@"^[a-zA-ZΑ-Ωα-ω ]{2,20}$", "LastName must be between 2 and 20 characters and contain only letters and spaces."));

        // Mobile validations
        mobile.Validations.Add(new RequiredRule<string> { ValidationMessage = "Mobile is required." });
        mobile.Validations.Add(new RegexRule(@"^\d{10}$", "Mobile must be 10 digits."));

        // City validations
        city.Validations.Add(new RequiredRule<string> { ValidationMessage = "City is required." });
        city.Validations.Add(new RegexRule(@"^[a-zA-ZΑ-Ωα-ω\s]+$", "City must contain only letters and spaces."));
        city.Validations.Add(new RegexRule(@"^[a-zA-ZΑ-Ωα-ω\s]{3,50}$", "City must be between 3 and 50 characters long."));

        // Address validations
        address.Validations.Add(new RequiredRule<string> { ValidationMessage = "Address is required." });
        address.Validations.Add(new RegexRule(@"^[a-zA-ZΑ-Ωα-ω0-9\s,./-]+$", "Address must contain only letters, numbers, spaces, and allowed special characters (`, . / -`)."));

        // Email validations (optional)
        email.Validations.Add(new RegexRule(@"^(|[^@\s]+@[^@\s]+\.[^@\s]+)$", "Invalid email format."));
    }

}
