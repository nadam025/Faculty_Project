using Lab1.Context;
using Lab1.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Validator
{
    public class UniqueEmailAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var instructor = (Instructor)validationContext.ObjectInstance;

            var db = (CompanyContext?)validationContext.GetService(typeof(CompanyContext));
            if (db == null)
            {
                throw new InvalidOperationException("CompanyContext is not available via Dependency Injection.");
            }

            string? email = value as string;
            if (string.IsNullOrEmpty(email))
                return ValidationResult.Success;

            bool exists = db.Instructors
                .Any(e => e.Email.ToLower() == email.ToLower() && e.Id != instructor.Id);

            if (exists)
            {
                return new ValidationResult("This email is already in use by another instructor.");
            }

            return ValidationResult.Success;
        }
    }
}
