using Npgsql;

namespace Schedule_db
{
    public static class ConnectDb
    {
        public const string ConnectionString =
            "Host=localhost;Port=1234;Database=Schedule;Username=postgres;Password=PASSWORD";

        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}