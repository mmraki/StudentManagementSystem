using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
  
        private static readonly List<Student> _students = new List<Student>();
        private static int _nextId = 1;


        [HttpGet]
        public IActionResult Index()
        {
            return View(_students);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                student.StudentId = _nextId++;
                _students.Add(student);
                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }
    }
}