using Microsoft.Data.Sqlite;
using IMClient.Model;
using IMClient.Model.Message;

namespace IMClient.Cache.Repositories
{
    public class ChatHistoryRepository : IDisposable
    {
        private readonly DbContext _dbContext;
        private readonly SqliteConnection _connection;

        public ChatHistoryRepository()
        {
            _dbContext = new DbContext();
            _connection = _dbContext.GetConnection();
        }

        public async Task SaveChatMessageAsync(string userId, ChatMessage chatMessage)
        {
            var command = _connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO chat_history (
                    chat_type, content_type, sender_id, sender_name, sender_avatar, 
                    receiver_id, content, is_read, is_sent_by_user, timestamp
                ) 
                VALUES (
                    @chatType, @contentType, @senderId, @senderName, @senderAvatar, 
                    @receiverId, @content, @isRead, @isSentByUser, @timestamp
                )";

            command.Parameters.AddWithValue("@chatType", chatMessage.ChatType);
            command.Parameters.AddWithValue("@contentType", chatMessage.ContentType);
            command.Parameters.AddWithValue("@senderId", chatMessage.SenderId);
            command.Parameters.AddWithValue("@senderName", chatMessage.SenderName);
            command.Parameters.AddWithValue("@senderAvatar", chatMessage.SenderAvatar ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@receiverId", chatMessage.ReceiverId);
            command.Parameters.AddWithValue("@content", chatMessage.Content);
            command.Parameters.AddWithValue("@isRead", chatMessage.IsRead ? 1 : 0);
            command.Parameters.AddWithValue("@isSentByUser", chatMessage.IsSentByUser ? 1 : 0);
            command.Parameters.AddWithValue("@timestamp", chatMessage.Timestamp.ToString("o"));

            await command.ExecuteNonQueryAsync();
        }

        public async Task<List<ChatMessage>> GetChatMessagesAsync(string userId, string friendId, int limit = 30, int offset = 0)
        {
            var messages = new List<ChatMessage>();
            var command = _connection.CreateCommand();
            command.CommandText = @"
                SELECT chat_type, content_type, sender_id, sender_name, sender_avatar, 
                       receiver_id, content, is_read, is_sent_by_user, timestamp
                FROM chat_history
                WHERE (sender_id = @userId AND receiver_id = @friendId) 
                      OR (receiver_id = @userId AND sender_id = @friendId)
                ORDER BY timestamp DESC
                LIMIT @limit OFFSET @offset";

            command.Parameters.AddWithValue("@userId", userId);
            command.Parameters.AddWithValue("@friendId", friendId);
            command.Parameters.AddWithValue("@limit", limit);
            command.Parameters.AddWithValue("@offset", offset);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                messages.Add(new ChatMessage
                {
                    ChatType = reader.GetString(0),
                    ContentType = reader.GetString(1),
                    SenderId = reader.GetString(2),
                    SenderName = reader.GetString(3),
                    SenderAvatar = reader.IsDBNull(4) ? null : reader.GetString(4),
                    ReceiverId = reader.GetString(5),
                    Content = reader.GetString(6),
                    IsRead = reader.GetInt32(7) == 1,
                    IsSentByUser = reader.GetInt32(8) == 1,
                    Timestamp = DateTime.Parse(reader.GetString(9))
                });
            }

            messages.Reverse();
            return messages;
        }

        public async Task SaveChatMessagesAsync(string userId, IEnumerable<ChatMessage> chatMessages)
        {
            using var transaction = _connection.BeginTransaction();
            try
            {
                foreach (var chatMessage in chatMessages)
                {
                    await SaveChatMessageAsync(userId, chatMessage);
                }
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void Dispose()
        {
            _dbContext?.Dispose();
        }
    }
}
