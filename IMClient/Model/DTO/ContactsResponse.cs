using System.Text.Json.Serialization;

namespace IMClient.Model.DTO
{
    public class ContactsResponse
    {
        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public ContactsData? Data { get; set; }
    }

    public class ContactsData
    {
        [JsonPropertyName("friends")]
        public List<FriendInfo> Friends { get; set; } = new();

        [JsonPropertyName("groups")]
        public List<object> Groups { get; set; } = new();
    }

    public class FriendInfo
    {
        [JsonPropertyName("userId")]
        public string UserId { get; set; } = string.Empty;

        [JsonPropertyName("userName")]
        public string UserName { get; set; } = string.Empty;

        [JsonPropertyName("avatar")]
        public string Avatar { get; set; } = string.Empty;
    }
} 