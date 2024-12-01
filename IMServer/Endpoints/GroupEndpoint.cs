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

                if (group == null)
                {
                    return Results.Json(new 
                    { 
                        code = "1201", 
                        message = "请求参数错误" 
                    });
                }   

                if (group.Members == null || group.Members.Length < 3)
                {
                    return Results.Json(new
                    {
                        code = "1205",
                        message = "创建群组至少需要3个成员"
                    });
                }

                if (!group.Members.Contains(group.Creator))
                {
                    return Results.Json(new
                    {
                        code = "1206",
                        message = "群组创建者必须在成员列表中"
                    });
                }
                
                if (!await group.GenerateGroupName())
                {
                    return Results.Json(new
                    {
                        code = "1207",
                        message = "生成群组名称失败"
                    });
                }   

                group.GenerateGroupId();

                
                var createdGroup = await GroupDbService.Instance.CreateGroupAsync(group);

                // 将群组ID添加到每个成员的Groups中
                foreach (var member in createdGroup.Members)
                {
                    await UserDbService.Instance.AddGroupToUserAsync(member, createdGroup.GroupId);
                }

                return Results.Json(new
                {
                    code = "0000",
                    message = "创建成功",
                    data = new { 
                        groupId = createdGroup.GroupId , 
                        groupName = createdGroup.GroupName,
                        creator = createdGroup.Creator,
                        adminId = createdGroup.AdminId,
                        members = createdGroup.Members
                    }
                });
            }
            catch (Exception ex)
            {
                return Results.Json(new
                {
                    code = "5200",
                    message = $"创建群组失败: {ex.Message}"
                });
            }
        });

        //根据群组ID获取群组信息,包括群组信息和群组成员信息
        group.MapPost("/groupinfo", async (HttpContext context) =>
        {
            try 
            {
                // 直接解析 JSON 数据为动态类型
                var requestGroup = await context.Request.ReadFromJsonAsync<Group>();
                var groupId = requestGroup?.GroupId;
                
                if (string.IsNullOrEmpty(groupId))
                {
                    return Results.Json(new 
                    { 
                        code = "1201", 
                        message = "群组ID不能为空" 
                    });
                }

                var group = await GroupDbService.Instance.GetGroupByIdAsync(groupId);
                
                if (group == null)
                {
                    return Results.Json(new 
                    { 
                        code = "1104", 
                        message = "群组不存在" 
                    });
                }

                var members = await UserDbService.Instance.GetUsersByIdsAsync(group.Members);

                return Results.Json(new
                {
                    code = "0000",
                    message = "获取成功",
                    data = new 
                    { 
                        group = new
                        {
                            groupId = group.GroupId,
                            groupName = group.GroupName,
                            avatar = group.Avatar,
                            creator = group.Creator,
                            adminId = group.AdminId,
                            members = group.Members
                        },
                        members = members?.Select(m => new 
                        {
                            userId = m.UserId,
                            userName = m.UserName,
                            avatar = m.Avatar
                        })
                    }
                });
            }
            catch (Exception ex)
            {
                return Results.Json(new
                {
                    code = "5101",
                    message = $"数据库查询错误: {ex.Message}"
                });
            }
        });
        return group;
    }
}