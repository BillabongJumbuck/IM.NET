using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json;

namespace IMServer.Models
{
    public class AddFriendInfo : SystemMessage
    {
        public AddFriendInfo()
        {
            SystemType = "friendRequest";
            MessageType = "SYSTEM";
        }

        [BsonElement("description")]
        public string Description { get; set; } = string.Empty;

        public override string ToJson()
        {
            var requestData = new
            {
                MessageId,
                SenderId,
                SenderName,
                SenderAvatar,
                ReceiverId,
                Content,
                MessageType,
                SystemType,
                Description
            };
            return JsonSerializer.Serialize(requestData);
        }
    }
}