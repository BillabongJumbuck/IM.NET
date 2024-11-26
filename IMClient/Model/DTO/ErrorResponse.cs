namespace IMClient.Model.DTO;

// 用于解析错误响应
public class ErrorResponse
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}