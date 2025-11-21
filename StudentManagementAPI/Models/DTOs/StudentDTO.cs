namespace StudentManagementAPI.Models.DTOs
{
    public class StudentDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? Address { get; set; }
        public int StateId { get; set; }
        public string? StateName { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public List<string>? Photos { get; set; }
        public List<string>? Subjects { get; set; }
    }
}

