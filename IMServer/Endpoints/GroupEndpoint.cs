using IMServer.Models;
using IMServer.Services;

namespace IMServer.Endpoints;

public static class GroupEndpoint
{
    public static RouteGroupBuilder MapGroupApi(this RouteGroupBuilder group)
    {
        group.MapPost("/create", async (HttpContext context) =>
        {
            try
            {
                var group = await context.Request.ReadFromJsonAsync<Group>();

                if (string.IsNullOrEmpty(group?.GroupName))
                {
                    return Results.Json(new
                    {
                        code = 1202,
                        message = "群组名称不能为空"
                    });
                }

                if (group.Members == null || group.Members.Length < 3)
                {
                    return Results.Json(new
                    {
                        code = 1205,
                        message = "创建群组至少需要3个成员"
                    });
                }

                group.AdminId = new string[] { group.Creator };

                if (!group.Members.Contains(group.Creator))
                {
                    return Results.Json(new
                    {
                        code = 1206,
                        message = "群组创建者必须在成员列表中"
                    });
                }
                
                if (!await group.GenerateGroupName())
                {
                    return Results.Json(new
                    {
                        code = 1207,
                        message = "生成群组名称失败"
                    });
                }   

                group.GenerateGroupId();

                
                var createdGroup = await GroupDbService.Instance.CreateGroupAsync(group);

                return Results.Json(new
                {
                    code = 0000,
                    message = "创建成功",
                    data = createdGroup
                });
            }
            catch (Exception ex)
            {
                return Results.Json(new
                {
                    code = 5200,
                    message = $"创建群组失败: {ex.Message}"
                });
            }
        });
        return group;
    }
}