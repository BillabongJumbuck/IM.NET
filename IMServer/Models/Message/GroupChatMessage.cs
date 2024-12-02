using MongoDB.Bson.Serialization.Attributes;

namespace IMServer.Models.Message
{
    [BsonDiscriminator("GroupChatMessage")]
    public class GroupChatMessage:ChatMessage
    {
        [BsonElement("groupId")]
        public string GroupId { get; set; } = null!;

        [BsonElement("groupAvatar")]
        public string GroupAvatar { get; set; } = null!;

        [BsonElement("groupName")]
        public string GroupName { get; set; } = null!;
        public  override string ToJson()
        {
            var messageData = new
            {
                ChatType,
                MessageId,
                SenderId,
                SenderName,
                SenderAvatar,
                ReceiverId,
                GroupId,
                Content,
                MessageType,
                Timestamp,
                GroupAvatar,
                IsRead,
                GroupName
            };
            return System.Text.Json.JsonSerializer.Serialize(messageData);
        }
    }
}
