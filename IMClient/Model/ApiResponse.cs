using System.Text.Json.Serialization;

namespace IMClient.Model
{
    public class ApiResponse
    {
        [JsonPropertyName("code")]
        public string Code { get; set; } = "";
        
        [JsonPropertyName("message")]
        public string Message { get; set; } = "";
        
        [JsonPropertyName("data")]
        public UserData? Data { get; set; }
    }

    public class UserData
    {
        [JsonPropertyName("userId")]
        public string UserId { get; set; } = "";
        [JsonPropertyName("userName")]
        public string UserName { get; set; } = "";
        [JsonPropertyName("password")]
        public string Password { get; set; } = "";
        [JsonPropertyName("avatar")]
        public string Avatar { get; set; } = "";
        [JsonPropertyName("friends")]
        public List<object> Friends { get; set; } = new();
        [JsonPropertyName("groups")]
        public List<object> Groups { get; set; } = new();
    }
}
