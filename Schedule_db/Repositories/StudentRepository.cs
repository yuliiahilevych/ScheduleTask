using Npgsql;
using NpgsqlTypes;
using Schedule_db.Models;

namespace Schedule_db.Repositories
{
    public class StudentRepository
    {
        private const string SelectQuery = @"
            SELECT s.student_id, s.group_id, s.first_name, s.last_name, s.email, s.birth_date, g.group_name
            FROM student s
            LEFT JOIN student_group g ON g.group_id = s.group_id";

        public List<Student> GetAll()
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(SelectQuery + " ORDER BY s.student_id", conn);
            return ReadList(cmd);
        }

        public List<Student> GetByGroup(int groupId)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(SelectQuery + " WHERE s.group_id = @id ORDER BY s.student_id", conn);
            cmd.Parameters.AddWithValue("id", groupId);
            return ReadList(cmd);
        }

        // пошук + фільтр за групою (0 = усі групи)
        private const string FilterCondition = @"
            WHERE (@group = 0 OR s.group_id = @group)
              AND (@search = '' OR s.last_name ILIKE @search || '%')";

        // за якими стовпцями можна сортувати (назва в програмі -> стовпець у базі)
        private static readonly Dictionary<string, string> SortColumns = new()
        {
            ["StudentId"] = "s.student_id",
            ["LastName"] = "s.last_name",
            ["FirstName"] = "s.first_name",
            ["Email"] = "s.email",
            ["BirthDate"] = "s.birth_date",
            ["GroupName"] = "g.group_name"
        };

        // одна сторінка студентів (сортування робить база, ще до поділу на сторінки)
        public List<Student> GetPage(int groupId, string search, int page, int pageSize,
                                     string sortBy, bool descending)
        {
            string column = SortColumns.GetValueOrDefault(sortBy, "s.last_name");
            string direction = descending ? "DESC" : "ASC";

            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(SelectQuery + FilterCondition + $@"
                ORDER BY {column} {direction}, s.student_id
                LIMIT @size OFFSET @offset", conn);
            cmd.Parameters.AddWithValue("group", groupId);
            cmd.Parameters.AddWithValue("search", search);
            cmd.Parameters.AddWithValue("size", pageSize);
            cmd.Parameters.AddWithValue("offset", (page - 1) * pageSize);
            return ReadList(cmd);
        }

        // скільки всього студентів підходить під пошук і фільтр
        public int Count(int groupId, string search)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM student s" + FilterCondition, conn);
            cmd.Parameters.AddWithValue("group", groupId);
            cmd.Parameters.AddWithValue("search", search);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public Student? GetById(int studentId)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(SelectQuery + " WHERE s.student_id = @id", conn);
            cmd.Parameters.AddWithValue("id", studentId);
            var list = ReadList(cmd);
            return list.Count > 0 ? list[0] : null;
        }

        public void Add(Student s)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                INSERT INTO student (group_id, first_name, last_name, email, birth_date)
                VALUES (@group, @first, @last, @email, @birth)", conn);
            AddParameters(cmd, s);
            cmd.ExecuteNonQuery();
        }

        public bool Update(Student s)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                UPDATE student
                SET group_id = @group, first_name = @first, last_name = @last,
                    email = @email, birth_date = @birth
                WHERE student_id = @id", conn);
            AddParameters(cmd, s);
            cmd.Parameters.AddWithValue("id", s.StudentId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int studentId)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand("DELETE FROM student WHERE student_id = @id", conn);
            cmd.Parameters.AddWithValue("id", studentId);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static void AddParameters(NpgsqlCommand cmd, Student s)
        {
            cmd.Parameters.Add("group", NpgsqlDbType.Integer).Value = (object?)s.GroupId ?? DBNull.Value;
            cmd.Parameters.AddWithValue("first", s.FirstName);
            cmd.Parameters.AddWithValue("last", s.LastName);
            cmd.Parameters.Add("email", NpgsqlDbType.Varchar).Value = (object?)s.Email ?? DBNull.Value;
            cmd.Parameters.Add("birth", NpgsqlDbType.Date).Value = (object?)s.BirthDate ?? DBNull.Value;
        }

        private static List<Student> ReadList(NpgsqlCommand cmd)
        {
            var students = new List<Student>();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                students.Add(new Student
                {
                    StudentId = r.GetInt32(0),
                    GroupId = r.IsDBNull(1) ? null : r.GetInt32(1),
                    FirstName = r.GetString(2),
                    LastName = r.GetString(3),
                    Email = r.IsDBNull(4) ? null : r.GetString(4),
                    BirthDate = r.IsDBNull(5) ? null : r.GetDateTime(5),
                    GroupName = r.IsDBNull(6) ? null : r.GetString(6)
                });
            }
            return students;
        }
    }
}