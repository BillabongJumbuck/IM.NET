using System.Net.WebSockets;
using IMClient.Model;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace IMClient.WebSocketService;

public class WebSocketConnection
{
    public static string? WebSocketUrl { get; set; }
    public static ClientWebSocket? WS { get; set; }

    private static bool _isReceivingMessages = false;

    public static event Action<Message>? OnMessageReceived;

    public static async Task ConnectWebSocket()
    {
        if (string.IsNullOrEmpty(WebSocketUrl))
            throw new InvalidOperationException("WebSocket URL is not set");
            
        WS = new ClientWebSocket();
        await WS.ConnectAsync(new Uri(WebSocketUrl), CancellationToken.None);
    }

    public static async Task SendMessage(Message message)
    {
        if (WS == null || WS.State != WebSocketState.Open)
            throw new InvalidOperationException("WebSocket connection is not initialized or is closed.");

        try
        {
            // 将 Message 对象序列化为 JSON 字符串
            string messageJson = message.ToJson();

            // 将 JSON 字符串发送到 WebSocket 服务器
            var messageBytes = Encoding.UTF8.GetBytes(messageJson);
            await WS.SendAsync(new ArraySegment<byte>(messageBytes), WebSocketMessageType.Text, true, CancellationToken.None);

            Console.WriteLine($"Message sent: {messageJson}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending message: {ex.Message}");
        }
    }


    // 接收消息
    public static async Task ReceiveMessage()
    {
        if (WS == null || WS.State != WebSocketState.Open)
            throw new InvalidOperationException("WebSocket connection is not initialized or is closed.");

        var buffer = new byte[1024 * 4];
        var receivedData = new List<byte>();

        try
        {
            while (WS.State == WebSocketState.Open)
            {
                var result = await WS.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                receivedData.AddRange(buffer.Take(result.Count));

                if (result.EndOfMessage)
                {
                    var messageJson = Encoding.UTF8.GetString(receivedData.ToArray());
                    receivedData.Clear();

                    // 反序列化为 Message 对象
                    var message = JsonSerializer.Deserialize<Message>(messageJson);

                    if (message != null)
                    {
                        // 触发接收消息事件
                        OnMessageReceived?.Invoke(message);
                    }
                }

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    Console.WriteLine("WebSocket connection closed by server.");
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in ReceiveMessage: {ex.Message}");
        }
    }

    public static void StartReceivingMessages()
    {
        if (!_isReceivingMessages)
        {
            _isReceivingMessages = true;
            Task.Run(async () =>
            {
                await ReceiveMessage();
            });
        }
    }
}