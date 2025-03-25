2025.03.25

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





#### 系统介绍

- 项目名称：myChat即时通讯聊天软件

- 项目功能

  - 用户管理
    - **注册**: 用户可以在软件客户端注册账号，设置昵称、头像等基本信息。
    - **登录**: 用户可以系统分配的ID和密码登录。
  - 好友管理
    - **添加好友**: 用户可以通过搜索其他用户的ID来发送好友申请。
    - **好友申请处理**: 收到好友申请的用户可以选择接受或拒绝。
    - **好友列表**: 展示用户的好友列表，查看好友的基本信息
    - **删除好友**: 用户可以从好友列表中移除不再联系的好友。
  - 群组管理
    - **创建群组**: 用户可以创建新的群聊，在创建群聊的同时邀请成员加入群组
    - **群组加入**: 不在群组内的用户可以通过群组ID申请查找群组，并提交加入群组的申请。群组加入申请会发送给群组创建者，并由群组创建者决定是否同意新成员加入。
    - **群组管理**: 群组创建者可以管理群组的基本信息，如群名、群头像等。
    - **解散群组**: 创建者可以解散群组，群组解散后所有成员将被移出。
  
  - 聊天
    - **私聊**: 用户可以与好友进行一对一的聊天。
    - **群聊**: 用户可以在群组内与多名成员进行聊天。
    - **聊天记录存储**：客户端长期保留聊天记录，方便用户查阅历史对话。
  - 通知消息处理
    - **好友申请通知**: 当收到好友申请时，以及申请做出回复后，系统会向用户发送通知。
    
    - **群组邀请通知**: 用户申请加入群组后，群组加入申请会发送给群组创建者，并由群组创建者决定是否同意新成员加入。
    
    - **群组变更通知**: 当群组有重要变更（如群名更改、头像更改、成员增减等）时，系统会通知群成员客户端实施更改。

#### 设计思路

- 客户端

![](https://qjm-typora.oss-cn-wuhan-lr.aliyuncs.com/typora202412071702862.png)

- 服务器

![](https://qjm-typora.oss-cn-wuhan-lr.aliyuncs.com/typora202412071719259.png)

#### 关键技术

- 面对对象
- Winform / Webform / WebAPI
  - 客户端：WPF MVVM，服务器： ASP.NET Core WebAPI
- 异常处理
- 数据库
  - MongoDB，OSS，SQLite
- LINQ
  - 使用LINQ操作构建HTTP报文的而请求体和响应体
  - 使用LINQ操作进行群转发的成员筛选
- 正则表达式
  - 用户注册时，匹配用户输入的用户名和密码，用户名只能包含中文字符、英文字母和数字，
- 文件操作
  - 设置头像读文件
- 网络数据通信
  - HTTP，WebSocket
- 多线程/异步编程
  - 使用WPF UI线程与后台线程分离和Dispatcher机制，保证UI线程的安全更新
  - 使用异步操作进行文件读写、网络通信和数据库操作，减少用户等待时间
