using Microsoft.AspNetCore.Mvc;
using act2mid.Data;

namespace act2mid.Controllers
{
    // BUG FIX: Duplicate file "DashboardController(1).cs" existed — DELETE that file from your project.
    // Only keep this one.
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string role = "Guest")
        {
            ViewBag.Role = role;
            ViewBag.TotalStudents = _context.Students.Count();
            ViewBag.TotalUsers = _context.UserRegistrations.Count();
            ViewBag.TotalEnrollments = _context.Enrollments.Count();
            return View();
        }
    }
}
