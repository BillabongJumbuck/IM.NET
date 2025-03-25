IMServer的正常启动需要配置一个MongoDB的数据库服务和阿里云OSS服务。
需要把IMServer/Services/PendingRequestBoxesDbService.cs中的10-13行

    private static readonly MongoDBContext _instance = new MongoDBContext();
    private readonly string _connectionString = "mongodb://***:***@***";
    private readonly string _databaseName = "***";
    private readonly IMongoDatabase _database;
改为正确的数据库连接字符串，以及
IMServer/Services/OssService.cs的7-10行

    private readonly string _endpoint = "***";
    private readonly string _accessKeyId = "***";
    private readonly string _accessKeySecret = "***";
    private readonly string _bucketName = "***";
改为正确的OSS连接信息，才能正常运行服务器。