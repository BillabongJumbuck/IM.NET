using IMServer.Database;
using IMServer.Models;
using Aliyun.OSS;

namespace IMServer.Router;

public static class UserEndpoints
{
    public static RouteGroupBuilder MapUserApi(this RouteGroupBuilder group)
    {
        group.MapPost("/register", static async (context) =>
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
                if (string.IsNullOrEmpty(form["UserName"]) || string.IsNullOrEmpty(form["Password"]))
                {
                    await context.Response.WriteAsJsonAsync(new
                    {
                        Code = "1002",
                        Message = "UserName and Password are required"
                    });
                    return;
                }

                var user = new User
                {
                    UserName = form["UserName"].ToString() ?? throw new ArgumentNullException("UserName"),
                    Password = form["Password"].ToString() ?? throw new ArgumentNullException("Password")
                };

                // 处理头像文件
                var avatarFile = form.Files.GetFile("Avatar");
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
                user.Password = user.ComputeSha256Hash(user.Password ?? throw new ArgumentNullException("Password"));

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
        group.MapPost("/login", static async (context) =>
        {
            // 从请求体JSON中获取用户名和密码
            var user = await context.Request.ReadFromJsonAsync<User>();
            if (user == null)
            {
                await context.Response.WriteAsJsonAsync(new
                {
                    Code = "1004",
                    Message = "Invalid request body"
                });
                return;
            }

            try
            {
                // 从数据库中获取用户信息
                var dbUser = await UserDbService.Instance.GetUserByUserIdAsync(user.UserId);
                
                if (dbUser == null)
                {
                    await context.Response.WriteAsJsonAsync(new
                    {
                        Code = "1005",
                        Message = "Invalid username or password"
                    });
                    return;
                }

                // 验证密码
                if (!dbUser.ValidatePassword(user.Password))
                {
                    await context.Response.WriteAsJsonAsync(new
                    {
                        Code = "1005",
                        Message = "Invalid username or password"
                    });
                    return;
                }

                // 返回成功响应（不返回密码）
                await context.Response.WriteAsJsonAsync(new
                {
                    Code = "0000",
                    Message = "登录成功!",
                    Data = new
                    {
                        dbUser.UserId,
                        dbUser.UserName,
                        dbUser.Avatar
                    }
                });
            }
            catch (Exception ex)
            {
                await context.Response.WriteAsJsonAsync(new
                    {
                        Code = "5000",
                        Message = $"Server error: {ex.Message}"
                    }
                );
            }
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