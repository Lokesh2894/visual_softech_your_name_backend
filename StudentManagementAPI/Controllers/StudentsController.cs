using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;
using StudentManagementAPI.Models.DTOs;
using System.Data;
using System.Text.Json;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public StudentsController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetAllStudents([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                using var connection = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                connection.Open();

                var countQuery = "SELECT COUNT(*) FROM student_master";
                using var countCommand = new MySqlCommand(countQuery, connection);
                var totalCount = Convert.ToInt32(countCommand.ExecuteScalar());

                var offset = (pageNumber - 1) * pageSize;
                var query = @"
                    SELECT sm.id, sm.name, sm.age, sm.date_of_birth, sm.address, sm.state_id, 
                           sm.phone_number, sm.photos, sn.name as state_name
                    FROM student_master sm
                    LEFT JOIN state_name sn ON sm.state_id = sn.id
                    ORDER BY sm.id
                    LIMIT @PageSize OFFSET @Offset";

                var students = new List<StudentDTO>();

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Offset", offset);
                    command.Parameters.AddWithValue("@PageSize", pageSize);

                    using var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        var student = new StudentDTO
                        {
                            Id = reader.GetInt32("id"),
                            Name = reader.GetString("name"),
                            Age = reader.GetInt32("age"),
                            DateOfBirth = reader.GetDateTime("date_of_birth"),
                            Address = reader.IsDBNull("address") ? null : reader.GetString("address"),
                            StateId = reader.GetInt32("state_id"),
                            StateName = reader.IsDBNull("state_name") ? null : reader.GetString("state_name"),
                            PhoneNumber = reader.GetString("phone_number"),
                            Photos = new List<string>(),
                            Subjects = new List<string>()
                        };

                        if (!reader.IsDBNull("photos"))
                        {
                            var photosJson = reader.GetString("photos");
                            try
                            {
                                student.Photos = JsonSerializer.Deserialize<List<string>>(photosJson) ?? new List<string>();
                            }
                            catch { }
                        }

                        students.Add(student);
                    }
                }

                foreach (var student in students)
                    {
                        var subjectsQuery = "SELECT subject FROM student_detail WHERE student_id = @StudentId";
                        using var subjectsCommand = new MySqlCommand(subjectsQuery, connection);
                    subjectsCommand.Parameters.AddWithValue("@StudentId", student.Id);
                    using var subjectsReader = subjectsCommand.ExecuteReader();
                    while (subjectsReader.Read())
                    {
                        student.Subjects?.Add(subjectsReader.GetString("subject"));
                    }
                }

                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var response = new PagedResponse<StudentDTO>
                {
                    Data = students,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = totalPages
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error: {ex.Message}" });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetStudent(int id)
        {
            try
            {
                using var connection = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                connection.Open();

                var query = @"
                    SELECT sm.id, sm.name, sm.age, sm.date_of_birth, sm.address, sm.state_id, 
                           sm.phone_number, sm.photos, sn.name as state_name
                    FROM student_master sm
                    LEFT JOIN state_name sn ON sm.state_id = sn.id
                    WHERE sm.id = @Id";

                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);

                using var reader = command.ExecuteReader();
                if (!reader.Read())
                {
                    return NotFound(new { message = "Student not found" });
                }

                var student = new StudentDTO
                {
                    Id = reader.GetInt32("id"),
                    Name = reader.GetString("name"),
                    Age = reader.GetInt32("age"),
                    DateOfBirth = reader.GetDateTime("date_of_birth"),
                    Address = reader.IsDBNull("address") ? null : reader.GetString("address"),
                    StateId = reader.GetInt32("state_id"),
                    StateName = reader.IsDBNull("state_name") ? null : reader.GetString("state_name"),
                    PhoneNumber = reader.GetString("phone_number"),
                    Photos = new List<string>(),
                    Subjects = new List<string>()
                };

                if (!reader.IsDBNull("photos"))
                {
                    var photosJson = reader.GetString("photos");
                    try
                    {
                        student.Photos = JsonSerializer.Deserialize<List<string>>(photosJson) ?? new List<string>();
                    }
                    catch { }
                }

                reader.Close();

                var subjectsQuery = "SELECT subject FROM student_detail WHERE student_id = @StudentId";
                using var subjectsCommand = new MySqlCommand(subjectsQuery, connection);
                subjectsCommand.Parameters.AddWithValue("@StudentId", id);
                using var subjectsReader = subjectsCommand.ExecuteReader();
                while (subjectsReader.Read())
                {
                    student.Subjects?.Add(subjectsReader.GetString("subject"));
                }

                return Ok(new[] { student });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult CreateStudent([FromBody] StudentCreateDTO dto)
        {
            try
            {
                using var connection = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                connection.Open();
                using var transaction = connection.BeginTransaction();

                try
                {
                    var insertQuery = @"
                        INSERT INTO student_master (name, age, date_of_birth, address, state_id, phone_number, photos, created_date)
                        VALUES (@Name, @Age, @DateOfBirth, @Address, @StateId, @PhoneNumber, @Photos, @CreatedDate)";

                    using var command = new MySqlCommand(insertQuery, connection, transaction);
                    command.Parameters.AddWithValue("@Name", dto.Name);
                    command.Parameters.AddWithValue("@Age", dto.Age);
                    command.Parameters.AddWithValue("@DateOfBirth", dto.DateOfBirth);
                    command.Parameters.AddWithValue("@Address", (object?)dto.Address ?? DBNull.Value);
                    command.Parameters.AddWithValue("@StateId", dto.StateId);
                    command.Parameters.AddWithValue("@PhoneNumber", dto.PhoneNumber);
                    command.Parameters.AddWithValue("@Photos", dto.Photos != null ? JsonSerializer.Serialize(dto.Photos) : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);

                    command.ExecuteNonQuery();
                    
                    using var getIdCommand = new MySqlCommand("SELECT LAST_INSERT_ID()", connection, transaction);
                    var studentId = Convert.ToInt32(getIdCommand.ExecuteScalar());

                    if (dto.Subjects != null && dto.Subjects.Count > 0)
                    {
                        foreach (var subject in dto.Subjects)
                        {
                            var detailQuery = "INSERT INTO student_detail (student_id, subject) VALUES (@StudentId, @Subject)";
                            using var detailCommand = new MySqlCommand(detailQuery, connection, transaction);
                            detailCommand.Parameters.AddWithValue("@StudentId", studentId);
                            detailCommand.Parameters.AddWithValue("@Subject", subject);
                            detailCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return Ok(new { message = "Student created successfully", id = studentId });
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error: {ex.Message}" });
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] UpdatePasswordRequest request)
        {
            try
            {
                if (request.Password != "72991")
                {
                    return BadRequest(new { message = "Wrong Password" });
                }

                using var connection = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                connection.Open();
                using var transaction = connection.BeginTransaction();

                try
                {
                    var updateQuery = @"
                        UPDATE student_master 
                        SET name = @Name, age = @Age, date_of_birth = @DateOfBirth, address = @Address, 
                            state_id = @StateId, phone_number = @PhoneNumber, photos = @Photos, updated_date = @UpdatedDate
                        WHERE id = @Id";

                    using var command = new MySqlCommand(updateQuery, connection, transaction);
                    command.Parameters.AddWithValue("@Id", id);
                    command.Parameters.AddWithValue("@Name", request.StudentData.Name);
                    command.Parameters.AddWithValue("@Age", request.StudentData.Age);
                    command.Parameters.AddWithValue("@DateOfBirth", request.StudentData.DateOfBirth);
                    command.Parameters.AddWithValue("@Address", (object?)request.StudentData.Address ?? DBNull.Value);
                    command.Parameters.AddWithValue("@StateId", request.StudentData.StateId);
                    command.Parameters.AddWithValue("@PhoneNumber", request.StudentData.PhoneNumber);
                    command.Parameters.AddWithValue("@Photos", request.StudentData.Photos != null ? JsonSerializer.Serialize(request.StudentData.Photos) : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@UpdatedDate", DateTime.Now);

                    var rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected == 0)
                    {
                        transaction.Rollback();
                        return NotFound(new { message = "Student not found" });
                    }

                    var deleteSubjectsQuery = "DELETE FROM student_detail WHERE student_id = @StudentId";
                    using var deleteCommand = new MySqlCommand(deleteSubjectsQuery, connection, transaction);
                    deleteCommand.Parameters.AddWithValue("@StudentId", id);
                    deleteCommand.ExecuteNonQuery();

                    if (request.StudentData.Subjects != null && request.StudentData.Subjects.Count > 0)
                    {
                        foreach (var subject in request.StudentData.Subjects)
                        {
                            var detailQuery = "INSERT INTO student_detail (student_id, subject) VALUES (@StudentId, @Subject)";
                            using var detailCommand = new MySqlCommand(detailQuery, connection, transaction);
                            detailCommand.Parameters.AddWithValue("@StudentId", id);
                            detailCommand.Parameters.AddWithValue("@Subject", subject);
                            detailCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return Ok(new { message = "Student updated successfully" });
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error: {ex.Message}" });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            try
            {
                using var connection = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection"));
                connection.Open();
                using var transaction = connection.BeginTransaction();

                try
                {
                    var deleteDetailsQuery = "DELETE FROM student_detail WHERE student_id = @StudentId";
                    using var deleteDetailsCommand = new MySqlCommand(deleteDetailsQuery, connection, transaction);
                    deleteDetailsCommand.Parameters.AddWithValue("@StudentId", id);
                    deleteDetailsCommand.ExecuteNonQuery();

                    var deleteMasterQuery = "DELETE FROM student_master WHERE id = @Id";
                    using var deleteMasterCommand = new MySqlCommand(deleteMasterQuery, connection, transaction);
                    deleteMasterCommand.Parameters.AddWithValue("@Id", id);
                    var rowsAffected = deleteMasterCommand.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        transaction.Rollback();
                        return NotFound(new { message = "Student not found" });
                    }

                    transaction.Commit();
                    return Ok(new { message = "Student deleted successfully" });
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error: {ex.Message}" });
            }
        }
    }
}

