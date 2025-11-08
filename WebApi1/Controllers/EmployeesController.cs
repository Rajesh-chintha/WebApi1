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
        public IActionResult AddEmployee(EmployeeBO emp)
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
                }

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Employee", ex.Message);
                return BadRequest(ModelState);
            }
            return Ok();
        }


        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            try
            {
                var employees = new List<EmployeeBO>();
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT employee_id, name, age, designation FROM EMPLOYEES";
                    using (var command = new SqlCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(new EmployeeBO
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Age = reader.GetInt32(2),
                                Designation = reader.GetString(3)
                            });
                        }
                    }
                }
                return Ok(employees);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Employee", ex.Message);
                return BadRequest(ModelState);
            }
        }

    }
}
