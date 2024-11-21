using System.Text.Json;
using IMServer.Models;
using IMServer.Services;

namespace IMServer.WebSocketServices
{
    public static class WebSocketMessageHandle
    {
        public static async Task HandleMessage(string message)
        {
            try
            {
                var baseMessage = JsonSerializer.Deserialize<ChatMessage>(message);
                if (baseMessage == null)
                {
                    Console.WriteLine("Invalid message format");
                    return;
                }

                switch (baseMessage.MessageType)
                {
                    case "CHAT":
                        var chatMessage = JsonSerializer.Deserialize<ChatMessage>(message);
                        if (chatMessage == null) return;
                        
                        var isSuccess = await WebSocketManager.Instance.SendMessageToUserAsync(
                            chatMessage.ReceiverId,
                            chatMessage.ToJson()
                        );
                        
                        await MessageBoxDbService.Instance.InsertMessageAsync(
                            chatMessage.ReceiverId,
                            chatMessage
                        );
                        break;
                        
                    case "SYSTEM":
                        var systemMessage = JsonSerializer.Deserialize<SystemMessage>(message);
                        if (systemMessage == null) return;
                        
                        await WebSocketManager.Instance.SendMessageToUserAsync(
                            systemMessage.ReceiverId,
                            systemMessage.ToJson()
                        );
                        
                        await MessageBoxDbService.Instance.InsertMessageAsync(
                            systemMessage.ReceiverId,
                            systemMessage
                        );
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling message: {ex.Message}");
            }
        }
    }
}