using MongoDB.Bson.Serialization.Attributes;

namespace IMServer.Models.Message
{
    public class GroupAvatarUpdateNotification : SystemMessage
    {
        [BsonElement("groupId")]
        public string GroupId { get; set; } = null!;

        [BsonElement("groupAvatar")]
        public string GroupAvatar { get; set; } = null!;

        public override string SystemType => "GroupAvatarUpdateNotification";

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
                GroupAvatar
            };
            return System.Text.Json.JsonSerializer.Serialize(messageData);
        }
    }
}