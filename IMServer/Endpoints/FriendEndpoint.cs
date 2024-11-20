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
                    if (addFriendInfo == null)
                    {
                        return Results.BadRequest(new 
                        { 
                            Code = "1004",
                            Message = "无效的请求体"
                        });
                    }

                    // 验证用户是否存在
                    var receiver = await UserDbService.Instance.GetUserByUserIdAsync(addFriendInfo.ReceiverId);
                    if (receiver == null)
                    {
                        return Results.BadRequest(new 
                        { 
                            Code = "1102",
                            Message = "用户不存在"
                        });
                    }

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

                    return Results.Ok(new 
                    { 
                        Code = "0000",
                        Message = success ? "好友请求已发送" : "好友请求已保存，用户当前不在线"
                    });
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(new 
                    { 
                        Code = "5000",
                        Message = $"服务器通用错误: {ex.Message}"
                    });
                }
            });

            return group;
        }
    }
}