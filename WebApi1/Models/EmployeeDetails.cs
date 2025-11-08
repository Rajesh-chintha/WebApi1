using System.ComponentModel.DataAnnotations;

namespace WebApi1.Models
{
    public class EmployeeDto
    {
        public int employee_id { get; set; }
        public string name { get; set; }
        public int age { get; set; }
        public string designation { get; set; }
    }

    public class EmployeeBO
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public string Designation { get; set; }

    }
}
