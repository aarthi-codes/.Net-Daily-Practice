
using Microsoft.AspNetCore.Mvc;
using StudentManagementMVC.Models;

namespace StudentManagementMVC.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            List<Student> students = new List<Student>()
            {
                new Student { Id = 1, Name = "Arun", Age = 22, Email = "arun@gmail.com" },
                new Student { Id = 2, Name = "Priya", Age = 21, Email = "priya@gmail.com" },
                new Student { Id = 3, Name = "Kumar", Age = 23, Email = "kumar@gmail.com" }
            };

            return View(students);
        }
    }
}
