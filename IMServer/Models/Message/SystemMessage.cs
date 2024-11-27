using IMServer.Models.Message;
using MongoDB.Bson.Serialization.Attributes;

namespace IMServer.Models
{
    public abstract class SystemMessage : BaseMessage
    {
        [BsonElement("systemType")]
        public abstract string SystemType { get; } 
        
        public override string MessageType { get; set; } = "SYSTEM";
    }
}
