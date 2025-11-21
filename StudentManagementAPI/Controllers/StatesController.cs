using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using StudentManagementAPI.Models.DTOs;
using System.Data;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StatesController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public StatesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetAllStates()
        {
            try
            {
                using var connection = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                connection.Open();

                var query = "SELECT id, name FROM state_name ORDER BY name";
                var states = new List<object>();

                using var command = new MySqlCommand(query, connection);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    states.Add(new
                    {
                        id = reader.GetInt32("id"),
                        name = reader.GetString("name")
                    });
                }

                return Ok(states);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult CreateState([FromBody] StateCreateDTO dto)
        {
            try
            {
                using var connection = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                connection.Open();

                var query = "INSERT INTO state_name (name) VALUES (@Name)";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Name", dto.Name);

                command.ExecuteNonQuery();
                
                using var getIdCommand = new MySqlCommand("SELECT LAST_INSERT_ID()", connection);
                var id = Convert.ToInt32(getIdCommand.ExecuteScalar());
                return Ok(new { message = "State created successfully", id = id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error: {ex.Message}" });
            }
        }
    }

    public class StateCreateDTO
    {
        public string Name { get; set; } = string.Empty;
    }
}

