namespace StudentManagementAPI.Models
{
    public class StudentMaster
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? Address { get; set; }
        public int StateId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Photos { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        
        public StateName? State { get; set; }
        public List<StudentDetail>? StudentDetails { get; set; }
    }
}

