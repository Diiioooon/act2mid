using Microsoft.AspNetCore.Mvc;
using act2mid.Data;
using act2mid.Models;

namespace act2mid.Controllers
{
    public class EnrollmentController : Controller
    {
        private readonly AppDbContext _context;

        public EnrollmentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Enrollment/Index
        public IActionResult Index(string search, string filterCourse)
        {
            var enrollments = _context.Enrollments.ToList();

            if (!string.IsNullOrEmpty(search))
                enrollments = enrollments
                    .Where(e => e.StudentName.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            if (!string.IsNullOrEmpty(filterCourse))
                enrollments = enrollments
                    .Where(e => e.Course == filterCourse)
                    .ToList();

            ViewBag.Search = search;
            ViewBag.FilterCourse = filterCourse;
            return View(enrollments);
        }

        // GET: /Enrollment/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Enrollment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Enrollment enrollment)
        {
            if (ModelState.IsValid)
            {
                enrollment.Date = DateTime.Now;
                _context.Enrollments.Add(enrollment);
                _context.SaveChanges();
                TempData["Success"] = "Enrollment added successfully.";
                return RedirectToAction("Index");
            }
            return View(enrollment);
        }

        // POST: /Enrollment/Delete/{id}
        // BUG FIX: Was a GET — changed to POST with AntiForgeryToken
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var enrollment = _context.Enrollments.Find(id);
            if (enrollment != null)
            {
                _context.Enrollments.Remove(enrollment);
                _context.SaveChanges();
                TempData["Success"] = "Enrollment deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}
