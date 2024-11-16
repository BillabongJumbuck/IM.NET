using IMServer.WebSocketServices;

namespace IMServer.Endpoints;

public static class WSEndpoint
{
    public static RouteGroupBuilder MapWSEndpoint(this RouteGroupBuilder group)
    {
        // WebSocket连接处理
        group.Map("", async (HttpContext context) =>
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = 400;
                return;
            }

            // 从请求头或query参数中获取用户ID
            var userId = context.Request.Query["userId"].ToString();
            if (string.IsNullOrEmpty(userId))
            {
                context.Response.StatusCode = 401;
                return;
            }

            try
            {
                await WebSocketManager.Instance.HandleConnectionAsync(context, userId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"WebSocket error: {ex.Message}");
            }
        });

        // 广播消息
        group.MapPost("/broadcast", async (HttpContext context) =>
        {
            using var reader = new StreamReader(context.Request.Body);
            var message = await reader.ReadToEndAsync();
            await WebSocketManager.Instance.BroadcastMessageAsync(message);
            return Results.Ok();
        });

        // 发送私信
        group.MapPost("/send/{userId}", async (string userId, HttpContext context) =>
        {
            using var reader = new StreamReader(context.Request.Body);
            string message = await reader.ReadToEndAsync();
            bool success = await WebSocketManager.Instance.SendMessageToUserAsync(userId, message);
            return success ? Results.Ok() : Results.NotFound("User not connected");
        });

        return group;
    }
}