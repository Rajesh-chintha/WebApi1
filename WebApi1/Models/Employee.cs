using System.ComponentModel.DataAnnotations;

namespace WebApi1.Models
{
    public class Employee
    {
        public int employee_id { get; set; }
        public string name { get; set; }
        public int age { get; set; }
        public string designation { get; set; }
    }
}
