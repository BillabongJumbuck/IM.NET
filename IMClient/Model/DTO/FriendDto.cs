using System.Text.Json.Serialization;

namespace IMClient.Model.DTO
{
    // 好友数据传输对象
    public class FriendDto
    {
        [JsonPropertyName("userId")]
        public string UserId { get; set; } = string.Empty;

        [JsonPropertyName("userName")]
        public string UserName { get; set; } = string.Empty;

        [JsonPropertyName("avatar")]
        public string Avatar { get; set; } = string.Empty;
    }
}
