using Moq;
using StudentApi.Models;
using StudentApi.Repositories.Interfaces;
using StudentApi.Services;
using StudentApi.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentApi.Tests.Services
{
    public class StudentServiceTests
    {
        [Fact]
        public void GetStudentById_ShouldReturnStudent_WhenStudentExists() 
        {
            var mockRepository = new Mock<IRepository<Student>>();

            var student = new Student
            {
                Id = 1,
                Name = "John Doe",
                Age = 20,
                Email = "test@gmail.com"
            };

            mockRepository.Setup(repo => repo.GetById(1)).Returns(student);

            var percentage = new PercentageGradeStrategy();
            var gpa = new GpaGradeStrategy();

            var service = new StudentService(mockRepository.Object, percentage, gpa);

            //Act
            Student? result = service.GetStudentById(1);

            //Assert
            Assert.NotNull(result);
            Assert.Equal(1, result!.Id);
            Assert.Equal("John Doe", result.Name);
        }
    }
}
