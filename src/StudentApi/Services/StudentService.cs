using StudentApi.Models;
using StudentApi.Repositories.Interfaces;
using StudentApi.Services.Interfaces;
using StudentApi.Strategies;
using StudentApi.Strategies.Interfaces;

namespace StudentApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly IRepository<Student> _repository;
        private readonly PercentageGradeStrategy _percentageStrategy;
        private readonly GpaGradeStrategy _gpaStrategy;
        public StudentService(
            IRepository<Student> repository, 
            PercentageGradeStrategy percentageGradeStrategy,
            GpaGradeStrategy gpaGradeStrategy)
        {
            _repository = repository;
            _percentageStrategy = percentageGradeStrategy;
            _gpaStrategy = gpaGradeStrategy;
        }
        public double CalculateGrade(int studentId, string gradeType)
        {
            Student? student = _repository.GetById(studentId);

            if (student == null)
            {
                throw new ArgumentException("Student not found.");
            }
            
            switch (gradeType.ToLower())
            {
                case "percentage":
                    return _percentageStrategy.Calculate(student.Marks, student.TotalMarks);

                case "gpa":
                    return _gpaStrategy.Calculate(student.Marks, student.TotalMarks);

                default:
                    throw new ArgumentException("Invalid grade type.");
            }
        }
        public IEnumerable<Student> GetAllStudents()
        {
            return _repository.GetAll();
        }
        public IEnumerable<Student> SearchStudents(string name)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                return Enumerable.Empty<Student>();
            }

            return _repository.GetAll()
                .Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        }
        public Student? GetStudentById(int id)
        {
            return _repository.GetById(id);
        }
        public void AddStudent(Student student)
        {
            _repository.Add(student);
        }
        public bool UpdateStudent(Student student)
        {
            return _repository.Update(student);
        }
        public bool DeleteStudent(int id)
        {
            return _repository.Delete(id);
        }

    }
}
