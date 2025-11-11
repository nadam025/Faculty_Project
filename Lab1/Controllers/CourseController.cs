using Lab1.Models;
using Lab1.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Controllers
{
    [Authorize]
    public class CourseController : Controller
    {
        private readonly IRepository<Course> _courseRepo;
        private readonly IRepository<Department> _departmentRepo;
        private readonly IRepository<Instructor> _instructorRepo;
        private readonly IRepository<InstructorCourse> _instructorCourseRepo;
        private readonly IRepository<DepartmentCourse> _departmentCourseRepo;

        public CourseController(
            IRepository<Course> courseRepo,
            IRepository<Department> departmentRepo,
            IRepository<Instructor> instructorRepo,
            IRepository<InstructorCourse> instructorCourseRepo,
            IRepository<DepartmentCourse> departmentCourseRepo)
        {
            _courseRepo = courseRepo;
            _departmentRepo = departmentRepo;
            _instructorRepo = instructorRepo;
            _instructorCourseRepo = instructorCourseRepo;
            _departmentCourseRepo = departmentCourseRepo;
        }

        // GET: All Courses
        public IActionResult Index()
        {
            var courses = _courseRepo.GetAll(
                c => c.InstructorCourses,
                c => c.DepartmentCourses
            );
            return View(courses);
        }

        // GET: Details
        public IActionResult Details(int id)
        {
            var course = _courseRepo.GetById(id,
                c => c.InstructorCourses,
                c => c.StudentCourses,
                c => c.DepartmentCourses
            );

            if (course == null) return NotFound();

            return View(course);
        }

        // GET: Add
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Departments = _departmentRepo.GetAll().ToList();
            ViewBag.SelectedDepartments = new List<int>();

            ViewBag.Instructors = _instructorRepo.GetAll().ToList();
            ViewBag.SelectedInstructors = new List<int>();

            return View(new Course());
        }

        // POST: Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Course course, int[] SelectedDepartments, int[] SelectedInstructors)
        {
            if (ModelState.IsValid)
            {
                _courseRepo.Add(course);
                _courseRepo.Save();

                // Departments
                if (SelectedDepartments != null && SelectedDepartments.Length > 0)
                {
                    foreach (var deptId in SelectedDepartments)
                    {
                        _departmentCourseRepo.Add(new DepartmentCourse
                        {
                            CourseId = course.Id,
                            DepartmentId = deptId
                        });
                    }
                    _departmentCourseRepo.Save();
                }

                // Instructors
                if (SelectedInstructors != null && SelectedInstructors.Length > 0)
                {
                    foreach (var instId in SelectedInstructors)
                    {
                        _instructorCourseRepo.Add(new InstructorCourse
                        {
                            CourseId = course.Id,
                            InstructorId = instId
                        });
                    }
                    _instructorCourseRepo.Save();
                }

                return RedirectToAction("Index");
            }

            // إعادة ViewBag عند الفشل
            ViewBag.Departments = _departmentRepo.GetAll().ToList();
            ViewBag.SelectedDepartments = SelectedDepartments?.ToList() ?? new List<int>();

            ViewBag.Instructors = _instructorRepo.GetAll().ToList();
            ViewBag.SelectedInstructors = SelectedInstructors?.ToList() ?? new List<int>();

            return View(course);
        }

        // GET: Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var course = _courseRepo.GetById(id,
                c => c.DepartmentCourses,
                c => c.InstructorCourses);

            if (course == null) return NotFound();

            ViewBag.Departments = _departmentRepo.GetAll().ToList();
            ViewBag.SelectedDepartments = course.DepartmentCourses.Select(dc => dc.DepartmentId).ToList();

            ViewBag.Instructors = _instructorRepo.GetAll().ToList();
            ViewBag.SelectedInstructors = course.InstructorCourses.Select(ic => ic.InstructorId).ToList();

            return View(course);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Course course, int[] SelectedDepartments, int[] SelectedInstructors)
        {
            if (id != course.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _courseRepo.Update(course);
                    _courseRepo.Save();

                    // تحديث Departments
                    var oldDepts = _departmentCourseRepo.GetAll().Where(dc => dc.CourseId == course.Id).ToList();
                    foreach (var dc in oldDepts) _departmentCourseRepo.Delete(dc);
                    _departmentCourseRepo.Save();

                    if (SelectedDepartments != null)
                    {
                        foreach (var deptId in SelectedDepartments)
                            _departmentCourseRepo.Add(new DepartmentCourse { CourseId = course.Id, DepartmentId = deptId });
                        _departmentCourseRepo.Save();
                    }

                    // تحديث Instructors
                    var oldInstructors = _instructorCourseRepo.GetAll().Where(ic => ic.CourseId == course.Id).ToList();
                    foreach (var ic in oldInstructors) _instructorCourseRepo.Delete(ic);
                    _instructorCourseRepo.Save();

                    if (SelectedInstructors != null)
                    {
                        foreach (var instId in SelectedInstructors)
                            _instructorCourseRepo.Add(new InstructorCourse { CourseId = course.Id, InstructorId = instId });
                        _instructorCourseRepo.Save();
                    }

                    return RedirectToAction("Index");
                }
                catch
                {
                    ModelState.AddModelError("", "Error updating course.");
                }
            }

            // إعادة ViewBag عند الفشل
            ViewBag.Departments = _departmentRepo.GetAll().ToList();
            ViewBag.SelectedDepartments = SelectedDepartments?.ToList() ?? new List<int>();

            ViewBag.Instructors = _instructorRepo.GetAll().ToList();
            ViewBag.SelectedInstructors = SelectedInstructors?.ToList() ?? new List<int>();

            return View(course);
        }

        // GET: Delete
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var course = _courseRepo.GetById(id);
            if (course == null) return NotFound();

            return View(course);
        }

        // POST: Delete
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var course = _courseRepo.GetById(id);
            if (course == null) return NotFound();

            // حذف الـ Relations أولاً
            var oldDepts = _departmentCourseRepo.GetAll().Where(dc => dc.CourseId == id).ToList();
            foreach (var dc in oldDepts) _departmentCourseRepo.Delete(dc);
            _departmentCourseRepo.Save();

            var oldInstructors = _instructorCourseRepo.GetAll().Where(ic => ic.CourseId == id).ToList();
            foreach (var ic in oldInstructors) _instructorCourseRepo.Delete(ic);
            _instructorCourseRepo.Save();

            _courseRepo.Delete(course);
            _courseRepo.Save();

            return RedirectToAction("Index");
        }
    }
}
