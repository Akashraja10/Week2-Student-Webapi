using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;
using StudentApi.Services.Interfaces;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        /*private static readonly List<Student> students =
        [
            new Student{ Id = 1, Name = "Ahash", Age = 26, Email = "ahash@test.com"},
            new Student{ Id = 2, Name = "Rahul", Age = 24, Email = "rahul@test.com"},
            new Student{ Id = 3, Name = "Manoj", Age = 22, Email = "manoj@test.com"}
        ];*/

        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            return Ok(_studentService.GetAllStudents());
        }

        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            Student? student =
                _studentService.GetStudentById(id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }
        [HttpPost]
        public IActionResult AddStudent([FromBody]Student student)
        {
            _studentService.AddStudent(student);
            return Ok(student);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent( int id, [FromBody]Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }

            bool updated = _studentService.UpdateStudent(student);
            
            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id, [FromBody] Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }

            bool deleted = _studentService.DeleteStudent(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }

}