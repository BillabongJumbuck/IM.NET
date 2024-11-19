namespace IMServer.Models
{
    public class GroupMessage : Message
    {
        public string Content { get; set; } = null!;
        public MessageContentType  ContentType;
        
        public override MessageType GetMessageType()
        {
            return MessageType.GROUP;
        }
    }
}
