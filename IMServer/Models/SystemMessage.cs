
namespace IMServer.Models
{
    public enum SystemMessageContent
    {
        SYSTEM,
        FRIEND_ADD_REQUEST,
        GROUP_ADD_REQUEST,
    }


    public class SystemMessage : Message
    {
        public SystemMessageContent Content { get; set; }
        public override MessageType GetMessageType()
        {
            return MessageType.SYSTEM;
        }
    }
}
