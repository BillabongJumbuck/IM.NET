using Microsoft.Data.Sqlite;
using System.IO;

namespace IMClient.Cache
{
    public class DbContext : IDisposable
    {
        private readonly SqliteConnection _connection;

        public DbContext()
        {
            // 数据存储在%TEMP%目录下
            string tempPath = Path.GetTempPath();
            string dbPath = Path.Combine(tempPath, "imclient.db");

            _connection = new SqliteConnection($"Data Source={dbPath}");
            _connection.Open();

            // 创建表
            CreateTables();
        }

        private void CreateTables()
        {
            var command = _connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS friend_cache (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    user_id TEXT NOT NULL,
                    friend_id TEXT NOT NULL,
                    friend_name TEXT NOT NULL,
                    friend_avatar TEXT,
                    last_update_time TEXT NOT NULL,
                    UNIQUE(user_id, friend_id)
                )";
            command.ExecuteNonQuery();
        }

        public SqliteConnection GetConnection()
        {
            return _connection;
        }

        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}