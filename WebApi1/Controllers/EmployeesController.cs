using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApi1.Models;

namespace WebApi1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly string connectionString;
        public EmployeesController(IConfiguration configuration)
        {
            connectionString = configuration["ConnectionStrings:SqlServerDb"] ?? "";
        }


        [HttpPost] 
        public IActionResult AddEmployee(EmployeeDto emp)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "INSERT INTO EMPLOYEES " +
                        "(name, age, designation) VALUES" +
                        "(@name, @age, @designation)";  

                    using (var command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", emp.Name);
                        command.Parameters.AddWithValue("@age", emp.Age);
                        command.Parameters.AddWithValue("@designation", emp.Designation);
                        command.ExecuteNonQuery();
                    }

                    //using (var command = connection.CreateCommand())
                    //{
                    //    command.CommandText = sql;
                    //    command.ExecuteNonQuery();
                    //}
                }

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Employee", ex.Message);
                return BadRequest(ModelState);
            }
            return Ok();
        }
    }
}
