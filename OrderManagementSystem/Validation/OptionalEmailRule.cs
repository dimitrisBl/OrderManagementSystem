

using System.Text.RegularExpressions;
using OrderManagementSystem.Interfaces;

namespace OrderManagementSystem.Validation;

public class OptionalEmailRule : IValidationRule<string>
{
    public string ValidationMessage { get; set; }

    public bool Check(string value)
    {
        // Αν είναι κενό, δεν κάνουμε καμία επικύρωση
        if (string.IsNullOrWhiteSpace(value))
        {
            return true; // Κενό email = έγκυρο
        }

        // Αν το πεδίο δεν είναι κενό, ελέγχουμε αν είναι έγκυρο email
        var emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(value, emailRegex);
    }
}
