namespace Schedule_db.Models
{
    // один рядок представлення v_teacher_load 
    public class TeacherLoad
    {
        public int TeacherId { get; set; }
        public long LessonsCount { get; set; }
    }
}
