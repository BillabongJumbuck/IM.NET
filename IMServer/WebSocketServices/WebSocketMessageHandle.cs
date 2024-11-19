   using IMServer.Models;
   using System.Text.Json;

   namespace IMServer.WebSocketServices
   {
       public class WebSocketMessageHandle
       {
           public static async Task HandleMessage(string message)
           {
               var messageObj = JsonSerializer.Deserialize<Message>(message);
               if (messageObj == null)
               {
                   Console.WriteLine("Invalid message in jsonSerializer");
                   return;
               }

               switch (messageObj.Type)
               {
                   case "private":
                   {
                       var receiverId = messageObj.ReceiverId;
                       if (WebSocketManager.Instance.IsUserOnline(receiverId))
                       {
                           var receiverConnection = WebSocketManager.Instance.SendMessageToUserAsync(receiverId, Message.ToJson(messageObj));
                       }
                   }
                       break;
                   case "group":
                   {
                       
                   }
                       break;
                   default:
                       return;
               }
           }
       }
   }