   using IMServer.Models;
   using System.Text.Json;
   using IMServer.Services;

   namespace IMServer.WebSocketServices
   {
       public static class WebSocketMessageHandle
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
                       var isSuccess = await WebSocketManager.Instance.SendMessageToUserAsync(receiverId, Message.ToJson(messageObj));
                       if (isSuccess)
                       {
                           messageObj.IsRead = true;
                       }
                       
                       await MessageBoxDbService.Instance.InsertMessageBoxAsync(receiverId, messageObj);
                   }
                       break;
                   case "group":
                   {
                       var groupId = messageObj.ReceiverId;
                       
                       var group = await GroupDbService.Instance.GetGroupByIdAsync(groupId);
                       if (group == null)
                       {
                           Console.WriteLine($"Group not found: {groupId}");
                           return;
                       }

                       if (!group.IsMember(messageObj.SenderId))
                       {
                           Console.WriteLine($"User {messageObj.SenderId} is not a member of group {groupId}");
                           return;
                       }

                       foreach (var memberId in group.Members.Where(m => m != messageObj.SenderId))
                       {
                           var isSuccess = await WebSocketManager.Instance.SendMessageToUserAsync(
                               memberId, 
                               Message.ToJson(messageObj)
                           );
                           
                           if (isSuccess)
                           {
                               messageObj.IsRead = true;
                           }
                           
                           await MessageBoxDbService.Instance.InsertMessageBoxAsync(memberId, messageObj);
                       }
                   }
                       break;
                   default:
                       return;
               }
           }
       }
   }