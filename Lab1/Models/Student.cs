using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models
{
    public class Student 
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public int Age { get; set; }
        [RegularExpression("[a-zA-Z]{3,15}", ErrorMessage = "Address must contain only letters (3-15 characters)")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [DataType(DataType.EmailAddress)]

        public string Email { get; set; }

        [Display(Name = "Department")]
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        public Department Department { get; set; }

        public ICollection<StudentCourse> StudentCourses { get; set; }
    }
}
