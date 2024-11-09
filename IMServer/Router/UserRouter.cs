using IMServer.Database;
using IMServer.Models;
using Aliyun.OSS;

namespace IMServer.Router;

public static class UserEndpoints
{
    public static RouteGroupBuilder MapUserApi(this RouteGroupBuilder group)
    {
        _ = group.MapPost("/register", static async (context) =>
        {
            try
            {
                if (!context.Request.HasFormContentType)
                {
                    await context.Response.WriteAsJsonAsync(new
                    {
                        Code = "1001",
                        Message = "Content type must be multipart/form-data"
                    });
                    return;
                }

                var form = await context.Request.ReadFormAsync();

                // 验证必要字段
                if (string.IsNullOrEmpty(form["username"]) || string.IsNullOrEmpty(form["password"]))
                {
                    await context.Response.WriteAsJsonAsync(new
                    {
                        Code = "1002",
                        Message = "Username and password are required"
                    });
                    return;
                }

                var user = new User
                {
                    UserName = form["username"].ToString() ?? throw new ArgumentNullException("username"),
                    Password = form["password"].ToString() ?? throw new ArgumentNullException("password")
                };

                // 处理头像文件
                var avatarFile = form.Files.GetFile("avatar");
                if (avatarFile != null)
                {
                    // 验证文件类型
                    if (!avatarFile.ContentType.StartsWith("image/"))
                    {
                        await context.Response.WriteAsJsonAsync(new
                        {
                            Code = "1003",
                            Message = "Invalid file type. Only images are allowed."
                        });
                        return;
                    }

                    // 上传到OSS并获取URL
                    string avatarUrl = await UploadToOSS(avatarFile);
                    user.Avatar = avatarUrl;
                }

                // 生成用户ID和密码哈希
                user.GenerateUniqueId();
                user.Password = user.ComputeSha256Hash(user.Password ?? throw new ArgumentNullException("password"));

                // 保存到数据库
                _ = await UserDbService.Instance.InsertUserAsync(user);

                // 返回成功响应（不返回密码）
                await context.Response.WriteAsJsonAsync(new
                {
                    Code = "0000",
                    Message = "注册成功!",
                    Data = new
                    {
                        user.UserId,
                        user.UserName,
                        user.Avatar
                    }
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

        // TODO: 登录的实现
        _ = group.MapPost("/login", static async (context) =>
        {
            await context.Response.WriteAsync("Login--UNIMPLEMENTED");
        });

        return group;
    }

    // OSS上传方法（以阿里云OSS为例）
private static async Task<string> UploadToOSS(IFormFile file)
{
    try
    {
        var endpoint = "oss-cn-wuhan-lr.aliyuncs.com";
        var accessKeyId = "LTAI5tDo4CcYW1MKX7cRDwoV";
        var accessKeySecret = "u0CeT2JEJgmFzaIksfUCpBsjAyGEMk";
        var bucketName = "im-net";

        var ossClient = new OssClient(endpoint, accessKeyId, accessKeySecret);
        
        using var stream = file.OpenReadStream();
        // 生成文件名：avatars/年月日/GUID.扩展名
        var fileName = $"avatars/{DateTime.Now:yyyyMMdd}/{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            _ = await Task.Run(() => ossClient.PutObject(bucketName, fileName, stream));
        
        return $"https://{bucketName}.{endpoint}/{fileName}";
    }
    catch (Exception ex)
    {
        throw new Exception($"Failed to upload file to OSS: {ex.Message}");
    }
}
}