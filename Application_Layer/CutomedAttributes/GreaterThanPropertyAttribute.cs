using System;
using System.ComponentModel.DataAnnotations;
namespace Application_Layer.CutomedAttributes
{

    public class GreaterThanPropertyAttribute : ValidationAttribute
    {
        private readonly string _comparisonProperty;

        public GreaterThanPropertyAttribute(string comparisonProperty)
        {
            _comparisonProperty = comparisonProperty;
        }

        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            var comparisonValue = validationContext.ObjectType
                .GetProperty(_comparisonProperty)?
                .GetValue(validationContext.ObjectInstance);

            if (value is DateOnly currentDate &&
                comparisonValue is DateOnly comparisonDate &&
                currentDate <= comparisonDate)
            {
                return new ValidationResult(
                    ErrorMessage ?? $"{validationContext.DisplayName} must be greater than {_comparisonProperty}.");
            }

            return ValidationResult.Success;
        }
    }
}
