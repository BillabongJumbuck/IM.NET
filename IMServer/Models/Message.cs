
namespace IMServer.Models
{
    public enum MessageType{
        SYSTEM, // 系统消息
        PRIVATE, // 私聊
        GROUP, // 群聊
    }
    public enum MessageContentType
    {
        TEXT,
        IMAGE,
    }
    public abstract class Message
    {
        public string MessageId { get; set; } = null!;
        public string SenderId { get; set; } = null!;
        public string SenderName { get; set; } = null!;
        public string ReceiverId { get; set; } = null!;
        public DateTime Timestamp { get; set; }

        public abstract MessageType GetMessageType();
    }
}
