using System.Net.WebSockets;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using IMServer.WebSocketServices;

public class WebSocketManager
{
    private static readonly Lazy<WebSocketManager> _instance = 
        new Lazy<WebSocketManager>(() => new WebSocketManager());
    
    private readonly ConcurrentDictionary<string, WebSocketConnection> _connections;

    public static WebSocketManager Instance => _instance.Value;
    
    private WebSocketManager()
    {
        _connections = new ConcurrentDictionary<string, WebSocketConnection>();
    }

    public async Task HandleConnectionAsync(HttpContext context, string userId)
    {
        // 验证是否为WebSocket请求
        if (!context.WebSockets.IsWebSocketRequest)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        // 获取并验证用户ID
        if (string.IsNullOrEmpty(userId))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        // 检查用户是否已经有活动连接
        var existingConnection = _connections.Values.FirstOrDefault(c => c.UserId == userId);
        if (existingConnection != null && 
            existingConnection.WebSocket.State == WebSocketState.Open)
        {
            await KeepConnectionAliveAsync(existingConnection);
            return;
        }

        // 只有在没有活动连接时才建立新连接
        using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
        var connection = new WebSocketConnection(userId, webSocket);

        await connection.WebSocket.SendAsync(
            // 发送欢迎消息
            new ArraySegment<byte>(Encoding.UTF8.GetBytes("Welcome to the WebSocket server!")),
            WebSocketMessageType.Text,
            true,
            CancellationToken.None
        );
        
        _connections.TryAdd(connection.ConnectionId, connection);
        await KeepConnectionAliveAsync(connection);
    }

    private async Task KeepConnectionAliveAsync(WebSocketConnection connection)
    {
        try
        {
            var buffer = new byte[1024 * 4];
            while (connection.WebSocket.State == WebSocketState.Open)
            {
                var result = await connection.WebSocket.ReceiveAsync(
                    new ArraySegment<byte>(buffer), CancellationToken.None);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await connection.WebSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        string.Empty,
                        CancellationToken.None);
                    _connections.TryRemove(connection.ConnectionId, out _);
                    break;
                }
                Console.WriteLine($"Received message: {Encoding.UTF8.GetString(buffer)}");
                // ... 处理其他消息类型 ...
            }
        }
        catch
        {
            // 发生异常时移除连接
            _connections.TryRemove(connection.ConnectionId, out _);
            throw;
        }
    }

    // 向指定用户发送消息
    public async Task<bool> SendMessageToUserAsync(string userId, string message)
    {
        var connection = _connections.Values.FirstOrDefault(c => c.UserId == userId);
        if (connection?.WebSocket.State == WebSocketState.Open)
        {
            try 
            {
                var bytes = Encoding.UTF8.GetBytes(message);
                await connection.WebSocket.SendAsync(
                    new ArraySegment<byte>(bytes),
                    WebSocketMessageType.Text,
                    true,  // endOfMessage: true 表示这是完整的消息
                    CancellationToken.None);
                return true;
            }
            catch
            {
                return false;
            }
        }
        return false;
    }

    // 向所有连接的客户端广播消息
    public async Task BroadcastMessageAsync(string message)
    {
        var tasks = _connections.Values
            .Where(c => c.WebSocket.State == WebSocketState.Open)
            .Select(async connection =>
            {
                try
                {
                    var bytes = Encoding.UTF8.GetBytes(message);
                    await connection.WebSocket.SendAsync(
                        new ArraySegment<byte>(bytes),
                        WebSocketMessageType.Text,
                        true,
                        CancellationToken.None);
                }
                catch
                {
                    // 发送失败时移除连接
                    _connections.TryRemove(connection.ConnectionId, out _);
                }
            });

        await Task.WhenAll(tasks);
    }

    // 添加获在线用户列表的方法
    public IEnumerable<string> GetOnlineUsers()
    {
        return _connections.Values
            .Where(c => c.WebSocket.State == WebSocketState.Open)
            .Select(c => c.UserId)
            .Distinct()
            .ToList();
    }
    
    // 检查某个用户是否在线
    public bool IsUserOnline(string userId)
    {
        return _connections.Values
            .Any(c => c.UserId == userId && c.WebSocket.State == WebSocketState.Open);
    }
}