namespace StudentManagementAPI.Models
{
    public class StudentDetail
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string Subject { get; set; } = string.Empty;
        
        public StudentMaster? StudentMaster { get; set; }
    }
}

