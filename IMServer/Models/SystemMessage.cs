using MongoDB.Bson.Serialization.Attributes;

namespace IMServer.Models
{
    public class SystemMessage : BaseMessage
    {
        [BsonElement("systemType")]
        public string SystemType { get; set; } = "notification";  // notification, friendRequest, groupInvite 等

        public override string MessageType { get; set; } = "SYSTEM";
    }
}
