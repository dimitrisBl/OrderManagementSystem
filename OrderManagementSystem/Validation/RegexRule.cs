using System.Text.RegularExpressions;
using OrderManagementSystem.Interfaces;

namespace OrderManagementSystem.Validation;

public class RegexRule : IValidationRule<string>
{
    public string ValidationMessage { get; set; }
    public string Pattern { get; }

    public RegexRule(string pattern, string message)
    {
        Pattern = pattern;
        ValidationMessage = message;
    }

    public bool Check(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        return Regex.IsMatch(value, Pattern);
    }
}
