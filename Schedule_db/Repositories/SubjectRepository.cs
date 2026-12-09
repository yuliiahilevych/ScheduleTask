using Npgsql;
using Schedule_db.Models;

namespace Schedule_db.Repositories
{
    // предмети через native SQL (Npgsql)
    public class SubjectRepository
    {
        // search = "" - усі предмети, інакше пошук за початком назви
        public List<Subject> GetAll(string search)
        {
            var list = new List<Subject>();
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                SELECT subject_id, name, credits, total_hours
                FROM subject
                WHERE @search = '' OR name ILIKE @search || '%'
                ORDER BY name", conn);
            cmd.Parameters.AddWithValue("search", search);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Subject
                {
                    SubjectId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Credits = reader.GetInt16(2),
                    TotalHours = reader.GetInt16(3)
                });
            }
            return list;
        }

        public void Add(Subject s)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                INSERT INTO subject (name, credits, total_hours)
                VALUES (@name, @credits, @hours)", conn);
            cmd.Parameters.AddWithValue("name", s.Name);
            cmd.Parameters.AddWithValue("credits", s.Credits);
            cmd.Parameters.AddWithValue("hours", s.TotalHours);
            cmd.ExecuteNonQuery();
        }

        public void Update(Subject s)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand(@"
                UPDATE subject
                SET name = @name, credits = @credits, total_hours = @hours
                WHERE subject_id = @id", conn);
            cmd.Parameters.AddWithValue("name", s.Name);
            cmd.Parameters.AddWithValue("credits", s.Credits);
            cmd.Parameters.AddWithValue("hours", s.TotalHours);
            cmd.Parameters.AddWithValue("id", s.SubjectId);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int subjectId)
        {
            using var conn = ConnectDb.GetConnection();
            using var cmd = new NpgsqlCommand("DELETE FROM subject WHERE subject_id = @id", conn);
            cmd.Parameters.AddWithValue("id", subjectId);
            cmd.ExecuteNonQuery();
        }
    }
}
