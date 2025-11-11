using Lab1.Validator;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Lab1.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }


        [Required(ErrorMessage = "Department name is required")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Location is required")]

        [ValidLocation] 
        public string? Location { get; set; }

        public ICollection<Student>? Students { get; set; }
        public ICollection<DepartmentCourse>? DepartmentCourses { get; set; }

    }
}
