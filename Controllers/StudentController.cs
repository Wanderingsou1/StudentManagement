using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Data;

namespace StudentPortal.Controllers
{
    public class StudentController : Controller
    {
        private readonly MyAppContext _context;
        public StudentController(MyAppContext context) => _context = context;

        public IActionResult Details(int id)
        {
            var student = _context.Students
                .Include(s => s.Department)
                .FirstOrDefault(s => s.Id == id);

            if (student == null) return NotFound();

            return View(student);
        }
    }
}
