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
                );

                CREATE TABLE IF NOT EXISTS chat_history(
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    chat_type TEXT NOT NULL,      
                    content_type TEXT NOT NULL,  
                    sender_id TEXT NOT NULL,    
                    sender_name TEXT NOT NULL,   
                    sender_avatar TEXT,        
                    receiver_id TEXT NOT NULL,   
                    content TEXT NOT NULL,      
                    is_read INTEGER NOT NULL,    
                    is_sent_by_user INTEGER NOT NULL, 
                    timestamp TEXT NOT NULL  
                );

                CREATE TABLE IF NOT EXISTS chat_records (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    friend_id TEXT NOT NULL,
                    friend_name TEXT NOT NULL,
                    friend_avatar TEXT,
                    last_message TEXT,
                    last_message_time TEXT,
                    user_id TEXT NOT NULL,
                    UNIQUE (friend_id, user_id)
                );

                ";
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