namespace IMServer.Models
{
    public class PrivateMessage : Message
    {
        public string Content { get; set; } = null!;
        public MessageContentType  ContentType;
        public override MessageType GetMessageType()
        {
            return MessageType.PRIVATE;
        }
    }
}
