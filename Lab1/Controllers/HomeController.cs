using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Lab1.Models;
using Lab1.Repository;
using Microsoft.EntityFrameworkCore;

public class HomeController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IRepository<Student> _studentRepo;
    private readonly IRepository<Instructor> _instructorRepo;
    private readonly IRepository<Course> _courseRepo;

    public HomeController(
        UserManager<IdentityUser> userManager,
        IRepository<Student> studentRepo,
        IRepository<Instructor> instructorRepo,
        IRepository<Course> courseRepo)
    {
        _userManager = userManager;
        _studentRepo = studentRepo;
        _instructorRepo = instructorRepo;
        _courseRepo = courseRepo;
    }

    public IActionResult Index()
    {
        return View();
    }

    [Authorize]
    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        var roles = await _userManager.GetRolesAsync(user);
        ViewBag.Roles = roles;

        if (roles.Contains("Student"))
        {
            // Ã·» »Ì«‰«  «·ÿ«·»
            var student = _studentRepo.GetAll(s => s.StudentCourses)
                                      .FirstOrDefault(s => s.Email == user.Email);
            return View("StudentDashboard", student);
        }
        else if (roles.Contains("Instructor"))
        {
            // Ã·» »Ì«‰«  «·„œ—”
            var instructor = _instructorRepo.GetAll(i => i.InstructorCourses)
                                            .FirstOrDefault(i => i.Email == user.Email);
            return View("InstructorDashboard", instructor);
        }
        else if (roles.Contains("Admin"))
        {
            // ··«œ„‰ „„ﬂ‰ ‰⁄—÷ ·ÊÕ…  Õﬂ„ ⁄«„…
            return View("AdminDashboard");
        }

        return View();
    }
}
