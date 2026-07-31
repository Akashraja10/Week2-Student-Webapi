using StudentApi.Models;

namespace StudentApi.Services.Interfaces
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAllStudents();
        Student? GetStudentById(int id);
        void AddStudent(Student student);
        bool UpdateStudent(Student student);
        bool DeleteStudent(int id);
        double CalculateGrade(int studentId, string gradeType);

    }
}
