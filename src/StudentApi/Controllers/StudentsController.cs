using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private static readonly List<Student> students =
        [
            new Student{ Id = 1, Name = "Ahash", Age = 26, Email = "ahash@test.com"},
            new Student{ Id = 2, Name = "Rahul", Age = 24, Email = "rahul@test.com"},
            new Student{ Id = 3, Name = "Manoj", Age = 22, Email = "manoj@test.com"}
        ];

        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(students);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            Student? student =
                students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

    }

}