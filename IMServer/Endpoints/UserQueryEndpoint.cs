using IMServer.Models;
using IMServer.Services;

namespace IMServer.Endpoints;

public static class UserQueryEndpoint
{
    public static RouteGroupBuilder MapUserQueryApi(this RouteGroupBuilder group)
    {
        // 返回用户所有的好友和群组，内容包括ID,名称，头像
        group.MapPost("/contacts", async (HttpContext context) =>
        {
            try
            {
                // 从请求体获取用户ID
                var request = await context.Request.ReadFromJsonAsync<User>();
                if (request?.UserId == null)
                {
                    return Results.BadRequest(new
                    {
                        Code = "1101",  // 查询相关错误从1100开始
                        Message = "用户ID不能为空"
                    });
                }

                // 获取用户信息
                var user = await UserDbService.Instance.GetUserByUserIdAsync(request.UserId);
                if (user == null)
                {
                    return Results.NotFound(new
                    {
                        Code = "1102",
                        Message = "用户不存在"
                    });
                }

                // 获取用户的好友和群组列表
                var friends = await UserDbService.Instance.GetUserFriendsAsync(request.UserId);
                var groups = await UserDbService.Instance.GetUserGroupsAsync(request.UserId);

                return Results.Ok(new
                {
                    Code = "0000",
                    Message = "获取成功",
                    Data = new
                    {
                        Friends = friends.Where(f => f.UserId != null),
                        Groups = groups.Where(g => g.GroupId != null)
                    }
                });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new
                {
                    Code = "5001",  // 查询相关的服务器错误
                    Message = $"查询失败: {ex.Message}"
                });
            }
        });

        // 根据ID查询用户信息
        group.MapPost("/userinfo", async (HttpContext context) =>
        {
            try
            {
                var request = await context.Request.ReadFromJsonAsync<User>();
                if (request?.UserId == null)
                {
                    return Results.BadRequest(new
                    {
                        Code = "1101",
                        Message = "用户ID不能为空"
                    });
                }

                var user = await UserDbService.Instance.GetUserByUserIdAsync(request.UserId);
                if (user == null)
                {
                    return Results.NotFound(new
                    {
                        Code = "1102",
                        Message = "用户不存在"
                    });
                }

                return Results.Ok(new
                {
                    Code = "0000",
                    Message = "获取成功",
                    Data = user
                });
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new
                {
                    Code = "5001",
                    Message = $"查询失败: {ex.Message}"
                });
            }
        });
        return group;
    }
}