using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentPortal.Data;
using StudentPortal.Models;

namespace StudentPortal.Controllers
{
    public class AccountController : Controller
    {
        private readonly MyAppContext _context;
        public AccountController(MyAppContext context) => _context = context;

        private void PopulateDepartments(object? selected = null)
        {
            ViewBag.Departments = new SelectList(_context.Departments.ToList(),
                                                 "DepartmentId",
                                                 "DepartmentName",
                                                 selected);
        }

        [HttpGet]
        public IActionResult Register()
        {
            PopulateDepartments();
            return View(new Student());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }

            PopulateDepartments(student.DepartmentId);
            return View(student);
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var student = _context.Students
                .FirstOrDefault(x => x.Username == model.Username && x.Password == model.Password);

            if (student != null)
            {
                HttpContext.Session.SetString("username", student.Username);
                HttpContext.Session.SetInt32("studentId", student.Id);
                return RedirectToAction("Details", "Student", new { id = student.Id });
            }

            ViewBag.Error = "Invalid username or password.";
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
