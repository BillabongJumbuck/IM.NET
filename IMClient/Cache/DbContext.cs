using Microsoft.Data.Sqlite;
using System.IO;

namespace IMClient.Cache
{
    public class DbContext : IDisposable
    {
        private readonly SqliteConnection _connection;
        private static readonly string AppDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "IMClient"
        );

        public DbContext()
        {
            // 确保应用程序数据目录存在
            if (!Directory.Exists(AppDataPath))
            {
                Directory.CreateDirectory(AppDataPath);
            }

            string dbPath = Path.Combine(AppDataPath, "imclient.db");
            string connectionString = $"Data Source={dbPath}";
            
            _connection = new SqliteConnection(connectionString);
            _connection.Open();
            CreateTables();
        }

        private void CreateTables()
        {
            var command = _connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS friend_cache (
                    user_id TEXT NOT NULL,
                    friend_id TEXT NOT NULL,
                    friend_name TEXT NOT NULL,
                    friend_avatar TEXT,
                    last_update_time TEXT NOT NULL,
                    PRIMARY KEY (user_id, friend_id)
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