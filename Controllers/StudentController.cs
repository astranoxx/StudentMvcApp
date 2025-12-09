using Microsoft.AspNetCore.Mvc;
using StudentMvcApp.Models;

namespace StudentMvcApp.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, StudentName = "Alice Johnson", Age = 15, Email = "alice@example.com" },
            new Student { Id = 2, StudentName = "Bob Smith", Age = 17, Email = "bob@example.com" },
            new Student { Id = 3, StudentName = "Charlie Brown", Age = 14, Email = "charlie@example.com" }
        };
        private static int nextId = 4;

        public IActionResult Index()
        {
            return View(students);
        }

        public IActionResult Details(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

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
                student.Id = nextId++;
                students.Add(student);
                TempData["SuccessMessage"] = "Student created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var existingStudent = students.FirstOrDefault(s => s.Id == id);
                if (existingStudent == null)
                {
                    return NotFound();
                }

                existingStudent.StudentName = student.StudentName;
                existingStudent.Age = student.Age;
                existingStudent.Email = student.Email;

                TempData["SuccessMessage"] = "Student updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            students.Remove(student);
            TempData["SuccessMessage"] = "Student deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        [AcceptVerbs("Get", "Post")]
        public IActionResult VerifyStudentName(string studentName)
        {
            if (students.Any(s => s.StudentName.Equals(studentName, StringComparison.OrdinalIgnoreCase)))
            {
                return Json($"Student name '{studentName}' is already in use.");
            }
            return Json(true);
        }
    }
}
