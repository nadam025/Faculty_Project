using Lab1.Context;
using Lab1.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Validator
{
    public class DepartmentSalaryValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var instructor = (Instructor)validationContext.ObjectInstance;

            if (value == null || instructor.DepartmentId == 0)
                return ValidationResult.Success;

            decimal salary = (decimal)value;

            var db = (CompanyContext?)validationContext.GetService(typeof(CompanyContext));
            if (db == null)
            {
                throw new InvalidOperationException("CompanyContext is not available via Dependency Injection.");
            }

            var department = db.Departments.FirstOrDefault(d => d.Id == instructor.DepartmentId);
            if (department == null)
                return ValidationResult.Success;

            if (department.Name.Equals("CS", StringComparison.OrdinalIgnoreCase))
            {
                if (salary <= 10000)
                    return new ValidationResult("Salary for CS department must be greater than 10,000");
            }
            else if (department.Name.Equals("Artificial Intelligence", StringComparison.OrdinalIgnoreCase))
            {
                if (salary <= 15000 || salary >= 50000)
                    return new ValidationResult("Salary for AI department must be between 15,000 and 50,000");
            }

            return ValidationResult.Success;
        }
    }
}
