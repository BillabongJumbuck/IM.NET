using IMClient.Model.UI;
using IMClient.Model.Message;

namespace IMClient.Cache.Repositories
{
    public class ChatRecordRepository
    {
        private readonly DbContext _dbContext;

        public ChatRecordRepository()
        {
            _dbContext = DbContext.Instance;
        }

        // 保存聊天记录
        public async Task SaveChatRecordAsync(ChatMessage chatMessage, FriendViewModel friend, string userId)
        {
            using var connection = _dbContext.GetConnection();
            using var transaction = await connection.BeginTransactionAsync();

            // 检查记录是否存在
            var checkCommand = connection.CreateCommand();
            checkCommand.CommandText = @"
                SELECT COUNT(1) FROM chat_records WHERE friend_id = $friendId AND user_id = $userId";
            checkCommand.Parameters.AddWithValue("$friendId", friend.FriendId);
            checkCommand.Parameters.AddWithValue("$userId", userId);

            var exists = Convert.ToInt32(await checkCommand.ExecuteScalarAsync()) > 0;

            if (exists)
            {
                // 更新记录
                var updateCommand = connection.CreateCommand();
                updateCommand.CommandText = @"
                    UPDATE chat_records
                    SET last_message = $lastMessage, last_message_time = $lastMessageTime
                    WHERE friend_id = $friendId AND user_id = $userId";
                updateCommand.Parameters.AddWithValue("$friendId", friend.FriendId);
                updateCommand.Parameters.AddWithValue("$lastMessage", chatMessage.Content);
                updateCommand.Parameters.AddWithValue("$lastMessageTime",
                    chatMessage.Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
                updateCommand.Parameters.AddWithValue("$userId", userId);

                await updateCommand.ExecuteNonQueryAsync();
            }
            else
            {
                // 插入记录
                var insertCommand = connection.CreateCommand();
                insertCommand.CommandText = @"
                    INSERT INTO chat_records (friend_id, friend_name, friend_avatar, last_message, last_message_time, user_id)
                    VALUES ($friendId, $friendName, $friendAvatar, $lastMessage, $lastMessageTime, $userId)";
                insertCommand.Parameters.AddWithValue("$friendId", friend.FriendId);
                insertCommand.Parameters.AddWithValue("$friendName", friend.Name);
                insertCommand.Parameters.AddWithValue("$friendAvatar", friend.Avatar ?? "");
                insertCommand.Parameters.AddWithValue("$lastMessage", chatMessage.Content);
                insertCommand.Parameters.AddWithValue("$lastMessageTime",
                    chatMessage.Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"));
                insertCommand.Parameters.AddWithValue("$userId", userId);

                await insertCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }


        // 根据当前用户 ID 获取聊天记录
        public async Task<List<FriendViewModel>> GetChatRecordsByUserIdAsync(string userId)
        {
            var chatRecords = new List<FriendViewModel>();

            using var command = _dbContext.GetConnection().CreateCommand();
            command.CommandText = @"
                SELECT friend_id, friend_name, friend_avatar, last_message, last_message_time
                FROM chat_records
                WHERE user_id = $userId
                ORDER BY datetime(last_message_time) DESC"; // 按时间降序排序
            command.Parameters.AddWithValue("$userId", userId);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                chatRecords.Add(new FriendViewModel
                {
                    FriendId = reader.GetString(0),
                    Name = reader.GetString(1),
                    Avatar = reader.GetString(2),
                    LastMessage = reader.GetString(3),
                    LastMessageTime = reader.GetString(4)
                });
            }

            return chatRecords;
        }
    }
}