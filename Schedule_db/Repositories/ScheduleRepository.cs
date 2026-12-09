using Npgsql;
using Schedule_db.Data;
using Schedule_db.Models;

namespace Schedule_db.Repositories
{
    public class ScheduleRepository
    {
        // ORM: розклад з представлення v_schedule (назва дня - функція weekday_name)
        // groupName = "" - усі групи, weekday = 0 - усі дні
        public List<ScheduleRow> Get(string groupName, int weekday)
        {
            using var db = new ScheduleContext();
            var query = db.Schedule.AsQueryable();

            if (groupName != "")
                query = query.Where(r => r.GroupName == groupName);
            if (weekday > 0)
                query = query.Where(r => r.Weekday == weekday);

            return query.OrderBy(r => r.GroupName)
                        .ThenBy(r => r.Weekday)
                        .ThenBy(r => r.LessonNumber)
                        .ToList();
        }

        // ORM: списки для форми "Нова пара"
        public List<Subject> GetSubjects()
        {
            using var db = new ScheduleContext();
            return db.Subjects.OrderBy(s => s.Name).ToList();
        }

        public List<Classroom> GetClassrooms()
        {
            using var db = new ScheduleContext();
            return db.Classrooms.OrderBy(c => c.Building).ThenBy(c => c.RoomNumber).ToList();
        }

        // native SQL: виклик збереженої процедури add_lesson (пункт 7)
        public void AddLesson(int subjectId, int teacherId, int classroomId, int weekday,
                              int lessonNumber, string lessonType, string weekType, int groupId)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(
                "CALL add_lesson(@subject, @teacher, @classroom, @weekday, @number, @type, @week, @group)", conn);
            cmd.Parameters.AddWithValue("subject", subjectId);
            cmd.Parameters.AddWithValue("teacher", teacherId);
            cmd.Parameters.AddWithValue("classroom", classroomId);
            cmd.Parameters.AddWithValue("weekday", weekday);
            cmd.Parameters.AddWithValue("number", lessonNumber);
            cmd.Parameters.AddWithValue("type", lessonType);
            cmd.Parameters.AddWithValue("week", weekType);
            cmd.Parameters.AddWithValue("group", groupId);
            cmd.ExecuteNonQuery();
        }

        // native SQL: одна пара за id (щоб заповнити форму редагування)
        public LessonInfo? GetLesson(int lessonId)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                SELECT lesson_id, subject_id, teacher_id, classroom_id,
                       weekday, lesson_number, lesson_type, week_type
                FROM lesson
                WHERE lesson_id = @id", conn);
            cmd.Parameters.AddWithValue("id", lessonId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new LessonInfo
            {
                LessonId = r.GetInt32(0),
                SubjectId = r.GetInt32(1),
                TeacherId = r.GetInt32(2),
                ClassroomId = r.GetInt32(3),
                Weekday = r.GetInt16(4),
                LessonNumber = r.GetInt16(5),
                LessonType = r.GetString(6),
                WeekType = r.GetString(7)
            };
        }

        // native SQL: зміна пари (групи не змінюються)
        public void UpdateLesson(LessonInfo l)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                UPDATE lesson
                SET subject_id = @subject, teacher_id = @teacher, classroom_id = @classroom,
                    weekday = @weekday, lesson_number = @number,
                    lesson_type = @type, week_type = @week
                WHERE lesson_id = @id", conn);
            cmd.Parameters.AddWithValue("subject", l.SubjectId);
            cmd.Parameters.AddWithValue("teacher", l.TeacherId);
            cmd.Parameters.AddWithValue("classroom", l.ClassroomId);
            cmd.Parameters.AddWithValue("weekday", (short)l.Weekday);
            cmd.Parameters.AddWithValue("number", (short)l.LessonNumber);
            cmd.Parameters.AddWithValue("type", l.LessonType);
            cmd.Parameters.AddWithValue("week", l.WeekType);
            cmd.Parameters.AddWithValue("id", l.LessonId);
            cmd.ExecuteNonQuery();
        }

        // native SQL + транзакція: спочатку зв'язки з групами, потім сама пара
        public void DeleteLesson(int lessonId)
        {
            using var conn = ConnectDb.GetConnection();
            using var tran = conn.BeginTransaction();

            using (var cmd = new NpgsqlCommand("DELETE FROM lesson_group WHERE lesson_id = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("id", lessonId);
                cmd.ExecuteNonQuery();
            }
            using (var cmd = new NpgsqlCommand("DELETE FROM lesson WHERE lesson_id = @id", conn, tran))
            {
                cmd.Parameters.AddWithValue("id", lessonId);
                cmd.ExecuteNonQuery();
            }

            tran.Commit();
        }
    }
}
