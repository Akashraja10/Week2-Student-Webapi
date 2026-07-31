using System.ComponentModel.DataAnnotations;

namespace StudentApi.DTO
{
    public class StudentUpdateDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Range(0, 100)]
        public int Age { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        public int Marks { get; set; }
        public int TotalMarks { get; set; }
    }
}
