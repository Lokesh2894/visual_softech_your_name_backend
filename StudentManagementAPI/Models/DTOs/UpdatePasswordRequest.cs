namespace StudentManagementAPI.Models.DTOs
{
    public class UpdatePasswordRequest
    {
        public int StudentId { get; set; }
        public string Password { get; set; } = string.Empty;
        public StudentCreateDTO StudentData { get; set; } = new();
    }
}

