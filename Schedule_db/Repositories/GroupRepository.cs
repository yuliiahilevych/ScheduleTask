using Npgsql;
using Schedule_db.Models;

namespace Schedule_db.Repositories
{
    public class GroupRepository
    {
        public List<StudentGroup> GetAll()
        {
            var groups = new List<StudentGroup>();
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                SELECT group_id, group_name, course_number, students_count
                FROM student_group
                ORDER BY group_id", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                groups.Add(Map(reader));
            return groups;
        }

        public StudentGroup? GetById(int groupId)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                SELECT group_id, group_name, course_number, students_count
                FROM student_group
                WHERE group_id = @id", conn);
            cmd.Parameters.AddWithValue("id", groupId);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Map(reader) : null;
        }

        public void Add(StudentGroup group)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                INSERT INTO student_group (group_name, course_number, students_count)
                VALUES (@name, @course, 0)", conn);
            cmd.Parameters.AddWithValue("name", group.GroupName);
            cmd.Parameters.AddWithValue("course", group.CourseNumber);
            cmd.ExecuteNonQuery();
        }

        public bool Update(StudentGroup group)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                UPDATE student_group
                SET group_name = @name, course_number = @course
                WHERE group_id = @id", conn);
            cmd.Parameters.AddWithValue("name", group.GroupName);
            cmd.Parameters.AddWithValue("course", group.CourseNumber);
            cmd.Parameters.AddWithValue("id", group.GroupId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool HasStudents(int groupId)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM student WHERE group_id = @id", conn);
            cmd.Parameters.AddWithValue("id", groupId);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        public bool Delete(int groupId)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand("DELETE FROM student_group WHERE group_id = @id", conn);
            cmd.Parameters.AddWithValue("id", groupId);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static StudentGroup Map(NpgsqlDataReader r) => new StudentGroup
        {
            GroupId = r.GetInt32(0),
            GroupName = r.GetString(1),
            CourseNumber = r.GetInt32(2),
            StudentsCount = r.GetInt32(3)
        };
    }
}