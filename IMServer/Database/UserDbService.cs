using IMServer.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace IMServer.Database
{
    public class UserDbService
    {
        private static readonly UserDbService _instance = new UserDbService();
        private static IMongoCollection<User>? _usersCollection;

        // 私有构造函数
        private UserDbService()
        {
            try
            {
                Console.WriteLine("Starting UserDbService initialization...");
                var dbContext = MongoDBContext.Instance;
                _usersCollection = dbContext.Users;
                
                if (_usersCollection == null)
                    throw new InvalidOperationException("Failed to initialize users collection");

                // 创建索引
                var indexOptions = new CreateIndexOptions { Unique = true };
                var indexKeys = Builders<User>.IndexKeys.Ascending(static x => x.UserId);
                _ = _usersCollection.Indexes.CreateOne(new CreateIndexModel<User>(indexKeys, indexOptions));
                
                Console.WriteLine("UserDbService initialized successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing UserDbService: {ex.Message}");
                throw;
            }
        }

        public static UserDbService Instance => _instance;

        // 插入新用户
        public async Task<User> InsertUserAsync(User user)
        {
            if (_usersCollection == null)
                throw new InvalidOperationException("Database not initialized");
            
            await _usersCollection.InsertOneAsync(user);
            return user;
        }

        public async Task<User> GetUserByUserIdAsync(string userId)
        {
            // 使用UserId字段查询，而不是_id
            return await _usersCollection.Find(x => x.UserId == userId).FirstOrDefaultAsync();
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            // 使用用户名查询
            return await _usersCollection.Find(x => x.UserName == username).FirstOrDefaultAsync();
        }
    }
}