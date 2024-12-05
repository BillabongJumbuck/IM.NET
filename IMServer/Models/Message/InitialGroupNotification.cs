using MongoDB.Bson.Serialization.Attributes;

namespace IMServer.Models.Message
{
    public class InitialGroupNotification : SystemMessage
    {
        [BsonElement("groupId")]
        public string GroupId { get; set; } = null!;

        [BsonElement("groupName")]
        public string GroupName { get; set; } = null!;

        [BsonElement("groupAvatar")]
        public string GroupAvatar { get; set; } = null!;

        [BsonElement("creator")]
        public string Creator { get; set; } = null!;

        public override string SystemType => "InitialGroupNotification";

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
                GroupName,
                GroupAvatar,
                Creator
            };
            return System.Text.Json.JsonSerializer.Serialize(messageData);
        }
    }
}
