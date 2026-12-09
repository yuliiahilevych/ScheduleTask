namespace Schedule_db.Models
{
    // один рядок представлення v_schedule
    public class ScheduleRow
    {
        public string GroupName { get; set; } = "";
        public short Weekday { get; set; }
        public short LessonNumber { get; set; }
        public string Subject { get; set; } = "";
        public string Teacher { get; set; } = "";
        public string Classroom { get; set; } = "";
        public string LessonType { get; set; } = "";
        public string WeekType { get; set; } = "";
        public string DayName { get; set; } = "";
        public int LessonId { get; set; }
    }
}
