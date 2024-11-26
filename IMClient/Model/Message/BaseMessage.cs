using System.Text.Json;

namespace IMClient.Model
{

    public abstract class BaseMessage
    {
        public string SenderId { get; set; } = null!;
        public string SenderName { get; set; } = null!;
        public string? SenderAvatar { get; set; } = null!;
        public string ReceiverId { get; set; } = null!;
        public string Content { get; set; } = null!;
        public bool IsRead { get; set; } = false;
        public bool IsSentByUser { get; set; }
        public abstract string MessageType { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // 序列化方法
        public virtual string ToJson()
        {
            return JsonSerializer.Serialize(this);
        }

        // 消息验证方法
        public virtual bool IsValid()
        {
            return !string.IsNullOrEmpty(SenderId) &&
                   !string.IsNullOrEmpty(ReceiverId) &&
                   !string.IsNullOrEmpty(Content);
        }
    }


}
