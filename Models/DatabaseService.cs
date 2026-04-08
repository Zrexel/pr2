using Microsoft.Data.Sqlite;

namespace pr2.Models
{
    public class DatabaseService
    {
        private string _connectionString = "Data Source=history.db";

        public DatabaseService()
        {
            SQLitePCL.Batteries.Init();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS History (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Expression TEXT NOT NULL,
                    Result TEXT NOT NULL
                )";
            command.ExecuteNonQuery();
        }

        public void SaveResult(string expr, string res)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open(); 
            var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO History (Expression, Result) VALUES ($expr, $res)";
            command.Parameters.AddWithValue("$expr", expr); 
            command.Parameters.AddWithValue("$res", res); 
            command.ExecuteNonQuery();
        }
    }
}