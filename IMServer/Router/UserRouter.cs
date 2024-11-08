using IMServer.Database;
using IMServer.Models;

namespace IMServer.Router;

public static class UserEndpoints
{
    public static RouteGroupBuilder MapUserApi(this RouteGroupBuilder group)
    {
        group.MapPost("/register", async (context) =>
        {
            try
            {
                var user = await context.Request.ReadFromJsonAsync<User>();
                if (user == null)
                {
                    await context.Response.WriteAsJsonAsync(new
                    {
                        Code = "1001",
                        Message = "Invalid request body"
                    });
                    return;
                }

                if (string.IsNullOrEmpty(user.Avatar))
                {
                    user.Avatar = "default.png";
                }

                user.GenerateUniqueId();
                user.Password = user.ComputeSha256Hash(user.Password);
                await UserDbService.Instance.InsertUserAsync(user);
                
                await context.Response.WriteAsJsonAsync(new
                {
                    Code = "0000",
                    Message = "注册成功!",
                    Data = user
                });
            }
            catch (Exception ex)
            {
                await context.Response.WriteAsJsonAsync(new
                {
                    Code = "5000",
                    Message = $"Server error: {ex.Message}"
                });
            }
        });
        
        group.MapGet("/details/{id}", async (context) =>
        {
            await context.Response.WriteAsync($"User Details {context.Request.RouteValues["id"]}");
        });

        // TODO: 登录的实现
        group.MapPost("/login", async (context) =>
        {
            await context.Response.WriteAsync("Login--UNIMPLEMENTED");
        });

        return group;
    }
}