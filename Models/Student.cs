namespace StudentPortal.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Student";
        public string Semester { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
        public string Hometown { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public double CGPA { get; set; }
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
