using System.ComponentModel.DataAnnotations;

namespace Lab1.Validator
{
    public class ValidLocationAttribute : ValidationAttribute
    {
        private readonly string[] _validLocations = { "Smart", "Fayoum", "Beni Swuef" };

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult("Location is required.");
            }

            string location = value.ToString()!;

            if (!_validLocations.Contains(location, StringComparer.OrdinalIgnoreCase))
            {
                return new ValidationResult(
                    $"Location must be one of: {string.Join(", ", _validLocations)}");
            }

            return ValidationResult.Success;
        }
    }
}