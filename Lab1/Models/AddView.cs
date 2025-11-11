using System.ComponentModel.DataAnnotations;

namespace Lab1.Models
{
    public class AddView
    {
        [Required]
        public string Name { get; set; }
        public int Age { get; set; }
        public string? Address { get; set; }

        [Required]
        public string Email { get; set; }
        

        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        // All Department
        public List<Department>? Departments { get; set; }

        // All Courses
        public List<Course>? Courses { get; set; }


        [Required(ErrorMessage = "Please select at least one course")]
        [MinLength(1, ErrorMessage = "Please select at least one course")]
        public List<int> SelectedCourseIds { get; set; } = new();
    }
}
