using System.Net.WebSockets;
using IMClient.Model;
using System.Text;
using System.Text.Json;

namespace IMClient.WebSocketService;

public class WebSocketConnection
{
    public static string? WebSocketUrl { get; set; }
    public static ClientWebSocket? WS { get; set; }

    public static async Task ConnectWebSocket()
    {
        if (string.IsNullOrEmpty(WebSocketUrl))
            throw new InvalidOperationException("WebSocket URL is not set");
            
        WS = new ClientWebSocket();
        await WS.ConnectAsync(new Uri(WebSocketUrl), CancellationToken.None);
    }

    public static async Task SendMessage(string message)
    {
        if (WS == null)
            throw new InvalidOperationException("WebSocket connection is not initialized");
        
        await WS.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(message)), WebSocketMessageType.Text, true, CancellationToken.None);
    }

    // 接收消息
    public static async Task ReceiveMessage()
    {
        if (WS == null)
            throw new InvalidOperationException("WebSocket 连接未初始化");
            
        var buffer = new byte[1024 * 4];
        var result = await WS.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
        // 将接收到的消息转换为Message对象
        var message = JsonSerializer.Deserialize<Message>(Encoding.UTF8.GetString(buffer));
        Console.WriteLine(message?.ToJson() ?? "Message is null");
    }
}