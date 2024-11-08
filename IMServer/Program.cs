using IMServer.Database;
using IMServer.Router;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// 确保数据库初始化
try 
{
    var dbContext = MongoDBContext.Instance;
    var userService = UserDbService.Instance;
    Console.WriteLine("Database initialized successfully");
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to initialize database: {ex.Message}");
    return;
}

// Configure the HTTP request pipeline.
app.MapGet("/hello", async (HttpContext context) =>
{
    context.Response.ContentType = "text/html";
    context.Response.StatusCode = 200;
    await context.Response.WriteAsync("<h1>Hello, World!</h1>");
});

app.MapGroup("/user").MapUserApi();


// Specify the port to listen on port 8080
app.Run("http://localhost:8080");
