namespace IMClient.Model.Message
{
    public class GroupChatMessage:ChatMessage
    {
        //群组ID
        public string GroupId { get; set; } = null!;

        public string GroupAvatar { get; set; } = null!;

        public string GroupName { get; set; } = null!;
        public GroupChatMessage()
        {
            ChatType = "group";   
        }
    }
}
