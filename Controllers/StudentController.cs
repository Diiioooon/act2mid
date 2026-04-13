using Microsoft.AspNetCore.Mvc;
using act2mid.Data;
using act2mid.Models;

namespace act2mid.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Student/Index
        public IActionResult Index(string? search, string? filterCourse)
        {
            var students = _context.Students.ToList();

            if (!string.IsNullOrEmpty(search))
                students = students
                    .Where(s => s.FirstName.Contains(search, StringComparison.OrdinalIgnoreCase)
                             || s.LastName.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            if (!string.IsNullOrEmpty(filterCourse))
                students = students
                    .Where(s => s.Course == filterCourse)
                    .ToList();

            ViewBag.Search = search;
            ViewBag.FilterCourse = filterCourse;
            return View(students);
        }

        // POST: /Student/Index — Add new student inline
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Student student)
        {
            // BUG FIX: ModelState.IsValid check was missing — invalid data was being saved
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();
                TempData["Success"] = $"Student '{student.FirstName} {student.LastName}' added successfully.";
                return RedirectToAction("Index");
            }
            var list = _context.Students.ToList();
            return View(list);
        }

        // GET: /Student/Details/{id}
        public IActionResult Details(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
                return RedirectToAction("Index");
            return View(student);
        }

        // GET: /Student/Edit/{id}
        public IActionResult Edit(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
                return RedirectToAction("Index");
            return View(student);
        }

        // POST: /Student/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student)
        {
            // BUG FIX: ModelState.IsValid check was missing on Edit POST
            if (ModelState.IsValid)
            {
                _context.Students.Update(student);
                _context.SaveChanges();
                TempData["Success"] = "Student updated successfully.";
                return RedirectToAction("Index");
            }
            return View(student);
        }

        // POST: /Student/Delete/{id}
        // BUG FIX: Delete was a GET action — dangerous (CSRF-vulnerable, browser prefetch can delete records).
        // Changed to POST with AntiForgeryToken. Views updated to use a form button.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
                TempData["Success"] = $"Student '{student.FirstName} {student.LastName}' deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}