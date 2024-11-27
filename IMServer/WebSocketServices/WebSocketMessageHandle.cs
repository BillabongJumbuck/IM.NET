using System.Text.Json;
using IMServer.Models;
using IMServer.Models.Message;
using IMServer.Services;

namespace IMServer.WebSocketServices
{
    public static class WebSocketMessageHandle
    {
        public static async Task HandleMessage(string message)
        {
            try
            {
                var chatMessage = JsonSerializer.Deserialize<ChatMessage>(message);
                if (chatMessage == null)
                {
                    Console.WriteLine("Invalid message format");
                    return;
                }

                chatMessage.GenerateMessageId();
                
                var isSuccess = await WebSocketManager.Instance.SendMessageToUserAsync(
                    chatMessage.ReceiverId,
                    chatMessage.ToJson()
                );

                await MessageBoxDbService.Instance.InsertMessageAsync(
                    chatMessage.ReceiverId,
                    chatMessage
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling message: {ex.Message}");
            }
        }
    }
}