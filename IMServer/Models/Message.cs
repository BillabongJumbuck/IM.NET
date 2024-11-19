using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IMServer.Models
{
    public enum MessageType
    {
        PRIVATE,
        GROUP
    }
    public abstract class Message
    {
        [BsonId]
        public ObjectId Id { get; set; }
        
        public string SenderId { get; set; } = null!;
        public string SenderName { get; set; } = null!;
        public string ReceiverId { get; set; } = null!;
        public string Content { get; set; } = null!;
        public bool IsRead { get; set; } = false;
        public string Type { get; set; } = null!;
        
        [BsonRepresentation(BsonType.DateTime)]
        public DateTime Timestamp { get; set; }

        public static string ToJson(Message message)
        {
            return JsonSerializer.Serialize(message);
        }
    }
}
