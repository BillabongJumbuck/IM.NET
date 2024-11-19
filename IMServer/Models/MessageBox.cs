using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IMServer.Models;

public class MessageBox
{
    [BsonId]
    public ObjectId Id { get; set; }

    [BsonElement("userId")]
    public string UserId { get; set; } = null!;
    
    [BsonElement("messages")]
    public List<Message> Messages { get; set; } = new List<Message>();
}