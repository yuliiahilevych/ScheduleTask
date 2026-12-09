namespace Schedule_db.Models
{
    // одна пара 
    public class LessonInfo
    {
        public int LessonId { get; set; }
        public int SubjectId { get; set; }
        public int TeacherId { get; set; }
        public int ClassroomId { get; set; }
        public int Weekday { get; set; }
        public int LessonNumber { get; set; }
        public string LessonType { get; set; } = "";
        public string WeekType { get; set; } = "";
    }
}
