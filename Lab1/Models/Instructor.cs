using Lab1.Validator;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models
{
    public class Instructor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [UniqueEmail]
        //[Remote("checkUniqueEmail", "Instructor")]
        public string Email { get; set; }         

        [Range(23, 65, ErrorMessage = "Age must be between 23 and 65")]
        public int Age { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Salary must be a positive number")]
        [Column(TypeName = "decimal(10,2)")]
        [DepartmentSalaryValidation]
        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public ICollection<InstructorCourse>? InstructorCourses { get; set; }


    }
}
