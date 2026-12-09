namespace Schedule_db.Models
{    public class StudentGroup
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; } = "";
        public int CourseNumber { get; set; }
        public int StudentsCount { get; set; }
        public override string ToString() => GroupName;
    }
}