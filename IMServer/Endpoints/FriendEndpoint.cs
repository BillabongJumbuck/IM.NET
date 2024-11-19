using IMServer.Models;
using IMServer.Services;

namespace IMServer.Endpoints
{
    public static class FriendEndpoint
    {
        public static RouteGroupBuilder MapFriendApi(this RouteGroupBuilder group)
        {
            group.MapPost("/add", async (HttpContext context) =>
            {
                try 
                {
                    var addFriendInfo = await context.Request.ReadFromJsonAsync<AddFriendInfo>();
                    if (addFriendInfo == null) return Results.BadRequest("Invalid request data");

                    // 设置系统消息的基本信息
                    addFriendInfo.Content = $"{addFriendInfo.SenderName} 请求添加您为好友";
                    
                    // 通过 WebSocket 发送消息
                    var success = await WebSocketManager.Instance.SendMessageToUserAsync(
                        addFriendInfo.ReceiverId,
                        addFriendInfo.ToJson()
                    );

                    // 保存到消息箱
                    await MessageBoxDbService.Instance.InsertMessageAsync(
                        addFriendInfo.ReceiverId,
                        addFriendInfo
                    );

                    return success ? 
                        Results.Ok() : 
                        Results.Ok(new { message = "消息已保存，用户当前不在线" });
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new { message = ex.Message });
                }
            });

            return group;
        }
    }
}