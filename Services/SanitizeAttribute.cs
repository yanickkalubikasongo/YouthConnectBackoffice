using System.ComponentModel.DataAnnotations;
using EquityYouthApp.Services;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class SanitizeAttribute : ValidationAttribute
{
    private readonly IStringSanitizerService _sanitizer;

    public SanitizeAttribute()
    {
        _sanitizer = new StringSanitizerService();
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is string str)
        {
            try
            {
                var sanitized = _sanitizer.Sanitize(str);

                // Met à jour la propriété avec la valeur nettoyée
                var property = validationContext.ObjectType.GetProperty(validationContext.MemberName!);
                property?.SetValue(validationContext.ObjectInstance, sanitized);
            }
            catch (ArgumentException ex)
            {
                var displayName = validationContext.DisplayName; // nom humain
                return new ValidationResult($"{displayName} : {ex.Message}");
            }
        }

        return ValidationResult.Success;
    }
}