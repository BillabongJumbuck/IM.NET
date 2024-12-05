using MongoDB.Bson.Serialization.Attributes;

namespace IMServer.Models.Message
{
    public class GroupNameUpdateNotification : SystemMessage
    {
        [BsonElement("groupId")]
        public string GroupId { get; set; } = null!;

        [BsonElement("groupName")]
        public string GroupName { get; set; } = null!;

        public override string SystemType => "GroupNameUpdateNotification";

        public override string ToJson()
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
                SystemType,
                Timestamp,
                IsRead,
                GroupId,
                GroupName
            };
            return System.Text.Json.JsonSerializer.Serialize(messageData);
        }
    }
}