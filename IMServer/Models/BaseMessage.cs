using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IMServer.Models
{
    [BsonDiscriminator(RootClass = true)]
    [BsonKnownTypes(typeof(ChatMessage), typeof(SystemMessage), typeof(AddFriendInfo), typeof(AddFriendResponse))]
    public abstract class BaseMessage
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("messageId")]
        public string MessageId => Id.ToString();

        [BsonElement("senderId")]
        public string SenderId { get; set; } = null!;

        [BsonElement("senderName")]
        public string SenderName { get; set; } = null!;

        [BsonElement("senderAvatar")]
        public string SenderAvatar { get; set; } = null!;

        [BsonElement("receiverId")]
        public string ReceiverId { get; set; } = null!;

        [BsonElement("content")]
        public string Content { get; set; } = null!;

        [BsonElement("isRead")]
        public bool IsRead { get; set; } = false;

        [BsonElement("messageType")]
        public abstract string MessageType { get; set; }

        [BsonElement("timestamp")]
        [BsonRepresentation(BsonType.DateTime)]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // 添加序列化方法
        public virtual string ToJson()
        {
            var messageData = new
            {
                MessageId,
                SenderId,
                SenderName,
                SenderAvatar,
                ReceiverId,
                Content,
                MessageType,
                Timestamp,
                IsRead
            };
            return System.Text.Json.JsonSerializer.Serialize(messageData);
        }

        // 添加消息验证方法
        public virtual bool IsValid()
        {
            return !string.IsNullOrEmpty(SenderId) && 
                   !string.IsNullOrEmpty(ReceiverId) && 
                   !string.IsNullOrEmpty(Content);
        }
    }
}