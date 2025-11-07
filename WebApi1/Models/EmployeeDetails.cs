using System.ComponentModel.DataAnnotations;

namespace WebApi1.Models
{
    public class EmployeeDto
    {
        [Required]
        public int id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public string Designation { get; set; }

    }
}
