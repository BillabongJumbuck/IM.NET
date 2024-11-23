using Microsoft.Data.Sqlite;
using IMClient.Model.DataBase;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IMClient.Cache.Repositories
{
    public class FriendCacheRepository : IDisposable
    {
        private readonly DbContext _dbContext;
        private readonly SqliteConnection _connection;

        public FriendCacheRepository()
        {
            _dbContext = new DbContext();
            _connection = _dbContext.GetConnection();
        }

        public async Task CacheFriendAsync(string userId, FriendDataBase friend)
        {
            var command = _connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO friend_cache (user_id, friend_id, friend_name, friend_avatar, last_update_time)
                VALUES (@userId, @friendId, @friendName, @friendAvatar, @lastUpdateTime)
                ON CONFLICT(user_id, friend_id) 
                DO UPDATE SET 
                    friend_name = @friendName,
                    friend_avatar = @friendAvatar,
                    last_update_time = @lastUpdateTime";

            command.Parameters.AddWithValue("@userId", userId);
            command.Parameters.AddWithValue("@friendId", friend.FriendId);
            command.Parameters.AddWithValue("@friendName", friend.FriendName);
            command.Parameters.AddWithValue("@friendAvatar", friend.FriendAvatar);
            command.Parameters.AddWithValue("@lastUpdateTime", friend.LastUpdateTime.ToString("yyyy-MM-dd HH:mm:ss"));

            await command.ExecuteNonQueryAsync();
        }

        public async Task CacheFriendsAsync(string userId, IEnumerable<FriendDataBase> friends)
        {
            using var transaction = _connection.BeginTransaction();
            try
            {
                foreach (var friend in friends)
                {
                    await CacheFriendAsync(userId, friend);
                }
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<List<FriendDataBase>> GetCachedFriendsAsync(string userId)
        {
            var friends = new List<FriendDataBase>();
            var command = _connection.CreateCommand();
            command.CommandText = @"
                SELECT friend_id, friend_name, friend_avatar, last_update_time 
                FROM friend_cache 
                WHERE user_id = @userId";
            command.Parameters.AddWithValue("@userId", userId);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                friends.Add(new FriendDataBase
                {
                    UserId = userId,
                    FriendId = reader.GetString(0),
                    FriendName = reader.GetString(1),
                    FriendAvatar = reader.IsDBNull(2) ? null : reader.GetString(2),
                    LastUpdateTime = DateTime.Parse(reader.GetString(3))
                });
            }

            return friends;
        }

        public void Dispose()
        {
            _dbContext?.Dispose();
        }
    }
}
