using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models
{
    public class Student : IEntity
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        [Range(5, 100)]
        public int Age { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}