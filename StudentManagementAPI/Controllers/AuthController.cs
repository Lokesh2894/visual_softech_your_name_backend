using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models.DTOs;
using StudentManagementAPI.Services;
using System.Data;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly JwtService _jwtService;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext context, JwtService jwtService, IConfiguration configuration)
        {
            _context = context;
            _jwtService = jwtService;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                using var connection = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                connection.Open();

                var query = "SELECT id, username, password FROM users WHERE username = @Username";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", request.Username);

                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    var storedPassword = reader["password"].ToString();
                    if (storedPassword == request.Password)
                    {
                        var token = _jwtService.GenerateToken(request.Username);
                        return Ok(new LoginResponse { Token = token, Message = "Login successful" });
                    }
                }

                return Unauthorized(new LoginResponse { Message = "Invalid Username or Password" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new LoginResponse { Message = $"Error: {ex.Message}" });
            }
        }
    }
}

