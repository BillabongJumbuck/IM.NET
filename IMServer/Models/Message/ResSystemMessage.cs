using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IMServer.Models.Message;

public abstract class ResSystemMessage : SystemMessage
{
    [BsonElement("accepted")]
    public bool Accepted { get; set; }

    [BsonElement("requestMessageId")]
    public string RequestMessageId { get; set; } = null!;
}