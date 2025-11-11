using Lab1.Validator;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab1.Models
{
    public class Course : IValidatableObject
    {
        [Key]
        public int Id { get; set; }
        [Required (ErrorMessage ="Title is required")]
        [UniqueCourseName]
        public string Title { get; set; }
        [Range(1,5, ErrorMessage ="Hours must be between 1 and 5")]
        public int Hours { get; set; }
        [Display(Name ="Total Mark")]
        //[Range(100,120, ErrorMessage ="Total Mark must be between 100 and 120")]
        public int? TotalMark { get; set; }

        [Display(Name = "Minimum Mark")]
        //[Range(50,60, ErrorMessage ="Minimum Mark must be between 50 and 60")]
        public int? MinMark { get; set; }
        public ICollection<DepartmentCourse>? DepartmentCourses { get; set; }

        public ICollection<Instructor>? Instructors { get; set; }
        public ICollection<StudentCourse>? StudentCourses { get; set; }

        public ICollection<InstructorCourse>? InstructorCourses { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (TotalMark.HasValue && MinMark.HasValue)
            {
                if (MinMark.Value >= TotalMark.Value)
                {
                    yield return new ValidationResult(
                        "Minimum mark must be less than Total mark.",
                        new[] { nameof(MinMark) });
                }
            }
        }

    }
}
