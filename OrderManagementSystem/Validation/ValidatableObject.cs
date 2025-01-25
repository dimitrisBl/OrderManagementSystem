
using OrderManagementSystem.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;


namespace OrderManagementSystem.Validation;

public class ValidatableObject<T> : ObservableObject 
{
    [AllowNull]
    private T _value;

    private bool _isValid;

    [Required]
    private string _errorMessage = string.Empty;

    public ObservableCollection<IValidationRule<T>> Validations { get; } = new();

    public T Value
    {
        get => _value;
        set
        {
            SetProperty(ref _value, value);
            Validate();
        }
    }

    public bool IsValid
    {
        get => _isValid;
        private set => SetProperty(ref _isValid, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public bool Validate()
    {
        var errors = Validations.Where(v => !v.Check(Value)).ToList();
        IsValid = !errors.Any();
        ErrorMessage = IsValid ? string.Empty : errors.First().ValidationMessage;
        return IsValid;
    }

}
