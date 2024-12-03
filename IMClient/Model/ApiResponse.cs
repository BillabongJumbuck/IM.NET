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
        [JsonPropertyName("id")]
        public IdInfo Id { get; set; } = new();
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

    public class IdInfo
    {
        public long Timestamp { get; set; }
        public string CreationTime { get; set; } = "";
    }

    public class GroupApiResponse
    {
        [JsonPropertyName("code")]
        public string Code { get; set; } = "";
        
        [JsonPropertyName("message")]
        public string Message { get; set; } = "";
        
        [JsonPropertyName("data")]
        public Group? Data { get; set; }
    }

    public class Group
    {
        [JsonPropertyName("groupId")]
        public string GroupId { get; set; } = "";

        [JsonPropertyName("groupName")]
        public string GroupName { get; set; } = "";
        
        [JsonPropertyName("groupAvatar")]
        public string GroupAvatar { get; set; } = "";

        [JsonPropertyName("creator")]
        public string Creator { get; set; } = "";

        [JsonPropertyName("adminId")]
        public string[] AdminId { get; set; } = Array.Empty<string>();

        [JsonPropertyName("members")]
        public string[] Members { get; set; } = Array.Empty<string>();
    }
}
