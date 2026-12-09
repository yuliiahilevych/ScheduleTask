namespace Schedule_db.Models
{
    // ORM
    public class Teacher
    {
        public int TeacherId { get; set; }
        public int? DepartmentId { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string? Email { get; set; }
        public string? Position { get; set; }
        public string? Phone { get; set; }

        public Department? Department { get; set; }

        public long LessonsCount { get; set; }

        public override string ToString() => $"{LastName} {FirstName}";
    }
}
