namespace IMClient.Model.Message
{
    public class GroupNameUpdateNotification : SystemMessage
    {
        public string GroupId { get; set; } = null!;
        
        public string GroupName { get; set; } = null!;

        public override string SystemType => "GroupNameUpdateNotification";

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
                GroupName
            };
            return System.Text.Json.JsonSerializer.Serialize(messageData);
        }
    }
}