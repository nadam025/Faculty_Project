using Lab1.Context;
using Lab1.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Validator
{
    public class UniqueCourseNameAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return ValidationResult.Success;

            string courseName = value.ToString()!.Trim();
            var course = (Course)validationContext.ObjectInstance;

            var db = (CompanyContext?)validationContext.GetService(typeof(CompanyContext));
            if (db == null)
            {
                throw new InvalidOperationException("CompanyContext is not available via Dependency Injection.");
            }

            bool exists = db.Courses
                .Any(c => c.Title.ToLower() == courseName.ToLower() && c.Id != course.Id);

            if (exists)
            {
                return new ValidationResult("A course with this name already exists.");
            }

            return ValidationResult.Success;
        }
    }
}
