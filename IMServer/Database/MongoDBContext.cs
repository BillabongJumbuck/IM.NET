using IMServer.Models;
using MongoDB.Driver;

namespace IMServer.Database
{
    public class MongoDBContext
    {
        private static readonly MongoDBContext _instance = new MongoDBContext();
        private readonly string _connectionString = "mongodb://NetUser:im_net_1105@47.94.135.9:27017/NET";
        private readonly string _databaseName = "NET";
        private readonly IMongoDatabase _database;

        // 私有构造函数，防止外部实例化
        private MongoDBContext()
        {
            try
            {
                var client = new MongoClient(_connectionString);
                _database = client.GetDatabase(_databaseName);
                // 同步等待集合创建完成
                _database.CreateCollectionAsync("Users").GetAwaiter().GetResult();
                _database.CreateCollectionAsync("Groups").GetAwaiter().GetResult();
                _database.CreateCollectionAsync("MessageBoxes").GetAwaiter().GetResult();
                _database.CreateCollectionAsync("PendingRequestBoxes").GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to initialize MongoDB connection", ex);
            }
        }

        // 公共静态属性，用于获取唯一实例
        public static MongoDBContext Instance
        {
            get { return _instance; }
        }

        public IMongoCollection<User> Users
        {
            get => _database.GetCollection<User>("Users");
        }

        public IMongoCollection<Group> Groups
        {
            get => _database.GetCollection<Group>("Groups");
        }
        
        public IMongoCollection<MessageBox> MessageBoxes
        {
            get => _database.GetCollection<MessageBox>("MessageBoxes");
        }
        
        public IMongoCollection<PendingRequestBox> PendingRequestBoxes
        {
            get => _database.GetCollection<PendingRequestBox>("PendingRequestBoxes");
        }
    }
}