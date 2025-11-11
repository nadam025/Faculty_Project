using Lab1.Filters;
using Lab1.Models;
using Lab1.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab1.Controllers
{
    [CheckDepartmentActionFilter]
    [DepartmentExceptionFilter]
    [Authorize(Roles ="Admin")]
    public class DepartmentController : Controller
    {
        private readonly IRepository<Department> _departmentRepo;

        public DepartmentController(IRepository<Department> departmentRepo)
        {
            _departmentRepo = departmentRepo;
        }

        [AddHeaderResultFilter]
        //[CacheResourceFilter(durationInSeconds: 120)]
        public IActionResult Index()
        {
            // استخدم الريبو بدل DbContext مباشرة
            var departments = _departmentRepo.GetAll(d => d.Students);
            return View(departments);
        }

        [HttpGet]
        public IActionResult AddWithLocation()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddWithLocation(Department department)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _departmentRepo.Add(department);
                    _departmentRepo.Save();
                    TempData["SuccessMessage"] = $"Department added successfully in {department.Location}!";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "An error occurred while saving.");
                }
            }
            return View(department);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Department dep)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _departmentRepo.Add(dep);
                    _departmentRepo.Save();
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "An error occurred while saving.");
                }
            }
            return View(dep);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var dep = _departmentRepo.GetById(id);
            if (dep == null)
                return NotFound();
            return View(dep);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Department dep)
        {
            if (id != dep.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _departmentRepo.Update(dep);
                    _departmentRepo.Save();
                    return RedirectToAction("Index");
                }
                catch (DbUpdateConcurrencyException)
                {
                    var existing = _departmentRepo.GetById(id);
                    if (existing == null)
                        return NotFound();

                    throw;
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "An error occurred while updating.");
                }
            }
            return View(dep);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var dep = _departmentRepo.GetById(id);
            if (dep == null)
                return NotFound();
            return View(dep);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var dep = _departmentRepo.GetById(id);
            if (dep != null)
            {
                _departmentRepo.Delete(dep);
                _departmentRepo.Save();
            }
            return RedirectToAction("Index");
        }
    }
}
