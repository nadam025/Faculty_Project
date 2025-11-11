using Lab1.Models;
using Lab1.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Controllers
{
    [Authorize(Roles = "Admin")]
    [Authorize(Roles = "Instructor")]

    public class InstructorController : Controller
    {
        private readonly IRepository<Instructor> _instructorRepo;
        private readonly IRepository<Department> _departmentRepo;
        private readonly IRepository<Course> _courseRepo;
        private readonly IRepository<InstructorCourse> _instructorCourseRepo;

        public InstructorController(
            IRepository<Instructor> instructorRepo,
            IRepository<Department> departmentRepo,
            IRepository<Course> courseRepo,
            IRepository<InstructorCourse> instructorCourseRepo)
        {
            _instructorRepo = instructorRepo;
            _departmentRepo = departmentRepo;
            _courseRepo = courseRepo;
            _instructorCourseRepo = instructorCourseRepo;
        }

        public IActionResult Index()
        {
            var instructors = _instructorRepo
                .GetAll(i => i.Department, i => i.InstructorCourses)
                .ToList();

            return View(instructors);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var instructor = _instructorRepo.GetById(id);
            if (instructor == null)
                return NotFound();

            _instructorRepo.Delete(instructor);
            _instructorRepo.Save();
            return RedirectToAction("Index");
        }
    }
}
