using System.ComponentModel.DataAnnotations;

namespace Lab1.Models
{
    public class InstructorCourse
    {
        [Key]
        public int Id { get; set; } 
        public int InstructorId { get; set; }
        public Instructor? Instructor { get; set; }

        public int CourseId { get; set; }
        public Course? Course { get; set; }
    }
}
