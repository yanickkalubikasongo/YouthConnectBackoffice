using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace EquityYouthApp.Services
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class ValidationDecimalAttribute : ValidationAttribute
    {
        private readonly int _precision;
        private readonly int _scale;

        public ValidationDecimalAttribute(int precision, int scale)
        {
            _precision = precision;
            _scale = scale;
            ErrorMessage = $"The field {{0}} must have at most {_precision - _scale} digits before the decimal point and {_scale} digits after the decimal point.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null) return ValidationResult.Success;

            if (value is decimal decValue)
            {
                var parts = decValue.ToString(CultureInfo.InvariantCulture).Split('.');
                int integerDigits = parts[0].TrimStart('-').Length;
                int fractionDigits = parts.Length > 1 ? parts[1].Length : 0;

                if (integerDigits > (_precision - _scale) || fractionDigits > _scale)
                    return new ValidationResult(ErrorMessage);
            }

            return ValidationResult.Success;
        }
    }
}