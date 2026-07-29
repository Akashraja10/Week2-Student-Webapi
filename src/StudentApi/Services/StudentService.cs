using StudentApi.Services.Interfaces;
using StudentApi.Models;
using StudentApi.Repositories.Interfaces;

namespace StudentApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly IRepository<Student> _repository;
        public StudentService(IRepository<Student> repository)
        {
            _repository = repository;
        }
        public IEnumerable<Student> GetAllStudents()
        {
            return _repository.GetAll();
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
