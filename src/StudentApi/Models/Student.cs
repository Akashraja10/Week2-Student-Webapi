using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models
{
    public class Student : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;      
        public int Age { get; set; }
        public string Email { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
        public DateTime CreatedOn { get; set; }
        public int Marks { get; set; }
        public int TotalMarks { get; set; }
    }
}