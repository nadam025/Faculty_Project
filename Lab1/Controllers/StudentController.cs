using Lab1.Models;
using Lab1.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Lab1.Controllers
{
    [Authorize(Roles = "Admin")]
    [Authorize(Roles = "Student")]

    public class StudentController : Controller
    {
        private readonly IRepository<Student> _studentRepo;
        private readonly IRepository<Department> _departmentRepo;
        private readonly IRepository<Course> _courseRepo;
        private readonly IRepository<StudentCourse> _studentCourseRepo;

        public StudentController(
            IRepository<Student> studentRepo,
            IRepository<Department> departmentRepo,
            IRepository<Course> courseRepo,
            IRepository<StudentCourse> studentCourseRepo)
        {
            _studentRepo = studentRepo;
            _departmentRepo = departmentRepo;
            _courseRepo = courseRepo;
            _studentCourseRepo = studentCourseRepo;
        }

        // Index
        public IActionResult Index()
        {
            var students = _studentRepo.GetAll().AsQueryable()
                .Include(s => s.Department)
                .ToList();
            return View(students);
        }

        // Details
        [HttpGet]
        public IActionResult Details(int id)
        {
            var student = _studentRepo.GetAll().AsQueryable()
                .Include(s => s.Department)
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // Add - GET
        [HttpGet]
        public IActionResult Add()
        {
            var viewModel = new AddView
            {
                Departments = _departmentRepo.GetAll().ToList(),
                Courses = _courseRepo.GetAll().ToList()
            };
            return View(viewModel);
        }

        // Add - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(AddView model)
        {
            if (model != null && model.Name.Length >= 3 && model.Name.Length <= 20)
            {
                var student = new Student
                {
                    Name = model.Name,
                    Age = model.Age,
                    Address = model.Address,
                    DepartmentId = model.DepartmentId,
                    Email = model.Email
                };

                _studentRepo.Add(student);
                _studentRepo.Save();

                if (model.SelectedCourseIds != null && model.SelectedCourseIds.Any())
                {
                    foreach (var courseId in model.SelectedCourseIds)
                    {
                        _studentCourseRepo.Add(new StudentCourse
                        {
                            StudentId = student.Id,
                            CourseId = courseId,
                            Grade = 0
                        });
                    }
                    _studentCourseRepo.Save();
                }

                return RedirectToAction("Index");
            }

            model.Departments = _departmentRepo.GetAll().ToList();
            model.Courses = _courseRepo.GetAll().ToList();
            return View(model);
        }

        // Edit - GET
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _studentRepo.GetById(id);
            if (student == null)
                return NotFound();

            var viewModel = new AddView
            {
                Name = student.Name,
                Age = student.Age,
                Address = student.Address,
                DepartmentId = student.DepartmentId,
                Email = student.Email,
                Departments = _departmentRepo.GetAll().ToList(),
                Courses = _courseRepo.GetAll().ToList(),
                SelectedCourseIds = _studentCourseRepo.GetAll()
                                    .Where(sc => sc.StudentId == id)
                                    .Select(sc => sc.CourseId)
                                    .ToList()
            };
            return View(viewModel);
        }

        // Edit - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, AddView model)
        {
            var student = _studentRepo.GetById(id);
            if (student == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                student.Name = model.Name;
                student.Age = model.Age;
                student.Address = model.Address;
                student.DepartmentId = model.DepartmentId;
                student.Email = model.Email;

                _studentRepo.Update(student);
                _studentRepo.Save();

                var existingCourses = _studentCourseRepo.GetAll().Where(sc => sc.StudentId == id).ToList();
                foreach (var sc in existingCourses)
                    _studentCourseRepo.Delete(sc);
                _studentCourseRepo.Save();

                if (model.SelectedCourseIds != null && model.SelectedCourseIds.Any())
                {
                    foreach (var courseId in model.SelectedCourseIds)
                    {
                        _studentCourseRepo.Add(new StudentCourse
                        {
                            StudentId = student.Id,
                            CourseId = courseId,
                            Grade = 0
                        });
                    }
                    _studentCourseRepo.Save();
                }

                return RedirectToAction("Index");
            }

            model.Departments = _departmentRepo.GetAll().ToList();
            model.Courses = _courseRepo.GetAll().ToList();
            return View(model);
        }

        // Delete - GET
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var student = _studentRepo.GetById(id);
            if (student == null)
                return NotFound();

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _studentRepo.GetById(id);
            if (student == null)
                return NotFound();

            var studentCourses = _studentCourseRepo.GetAll()
                                  .Where(sc => sc.StudentId == id)
                                  .ToList();


            if (student.StudentCourses != null && student.StudentCourses.Any())
            {
                foreach (var sc in student.StudentCourses.ToList())
                {
                    _studentCourseRepo.Delete(sc);
                }
                _studentCourseRepo.Save();
            }

            _studentRepo.Delete(student); 
            _studentRepo.Save();

            return RedirectToAction("Index");
        }

    }
}
