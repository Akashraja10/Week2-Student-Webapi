using Microsoft.AspNetCore.Mvc;
using StudentApi.DTO;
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
        private static StudentReadDto MapToReadDto(Student student)
        {
            return new StudentReadDto
            {
                Id = student.Id,
                Name = student.Name,
                Age = student.Age,
                Email = student.Email
            };
        }
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController
            (IStudentService studentService, 
            ILogger<StudentsController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            var students = _studentService.GetAllStudents()
            .Select(student => MapToReadDto(student)).ToList();

            return Ok(students);
        }
        [HttpGet("search")]
        public IActionResult SearchStudents(string name)
        {
            var students = _studentService.SearchStudents(name)
                .Select(student => MapToReadDto(student)).ToList();
            
            return Ok(students);
        }


        [HttpGet("{id}/grade")]
        public IActionResult GetGrade(int id, string gradeType)
        {
            try
            {
                double grade = _studentService.CalculateGrade(id, gradeType);

                return Ok(new
                {
                    StudentId = id,
                    GradeType = gradeType,
                    Grade = grade
                });
            }
            catch( ArgumentException ex)
            {
                _logger.LogWarning(ex, "Student with Id {StudentId} not found.", id);
                return NotFound();
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            Student? student =
                _studentService.GetStudentById(id);

            if (student == null)
            {
                _logger.LogWarning(
                   "Student with Id {StudentId} was not found.",
                   id);

                return NotFound();
            }

            StudentReadDto dto = MapToReadDto(student);
            return Ok(dto);
        }
        [HttpPost]
        public IActionResult AddStudent([FromBody]StudentCreateDto dto)
        {
            Student student = new Student
            {
                Name = dto.Name,
                Age = dto.Age,
                Email = dto.Email,
                CreatedOn = DateTime.UtcNow,
                IsDeleted = false
            };

            _studentService.AddStudent(student);
            StudentReadDto readDto = MapToReadDto(student);
            
            _logger.LogInformation(
                "Student created successfully with Id {StudentId}",
                student.Id);

            return CreatedAtAction(nameof(GetStudent), 
                new { id = readDto.Id}, readDto);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent( int id, [FromBody] StudentUpdateDto dto)
        {
            Student student = new Student
            {
                Id = id,
                Name = dto.Name,
                Age = dto.Age,
                Email = dto.Email
            };

            bool updated = _studentService.UpdateStudent(student);
            
            if (!updated)
            {
                _logger.LogWarning(
                   "Student with Id {StudentId} was not found.",
                   id);

                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            bool deleted = _studentService.DeleteStudent(id);

            if (!deleted)
            {
                _logger.LogWarning(
                   "Student with Id {StudentId} was not found.",
                   id);
                return NotFound();
            }

            return NoContent();
        }
    }

}