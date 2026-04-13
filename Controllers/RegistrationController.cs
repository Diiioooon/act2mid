using Microsoft.AspNetCore.Mvc;
using act2mid.Data;
using act2mid.Models;

namespace act2mid.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly AppDbContext _context;

        public RegistrationController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Registration/Index
        public IActionResult Index(string search)
        {
            var users = _context.UserRegistrations.ToList();

            if (!string.IsNullOrEmpty(search))
                users = users
                    .Where(u => u.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                             || u.Email.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            ViewBag.Search = search;
            return View(users);
        }

        // GET: /Registration/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Registration/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(UserRegistration user)
        {
            if (ModelState.IsValid)
            {
                _context.UserRegistrations.Add(user);
                _context.SaveChanges();
                TempData["Success"] = $"User '{user.Name}' registered successfully.";
                return RedirectToAction("Index");
            }
            return View(user);
        }

        // GET: /Registration/Edit/{id}
        public IActionResult Edit(int id)
        {
            var user = _context.UserRegistrations.Find(id);
            if (user == null)
                return RedirectToAction("Index");
            return View(user);
        }

        // POST: /Registration/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UserRegistration user)
        {
            if (ModelState.IsValid)
            {
                _context.UserRegistrations.Update(user);
                _context.SaveChanges();
                TempData["Success"] = "User updated successfully.";
                return RedirectToAction("Index");
            }
            return View(user);
        }

        // POST: /Registration/Delete/{id}
        // BUG FIX: Was a GET — changed to POST with AntiForgeryToken
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var user = _context.UserRegistrations.Find(id);
            if (user != null)
            {
                _context.UserRegistrations.Remove(user);
                _context.SaveChanges();
                TempData["Success"] = $"User '{user.Name}' deleted.";
            }
            return RedirectToAction("Index");
        }
    }
}
