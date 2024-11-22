using System.Text.Json;

namespace IMClient.Model
{
    public class AddFriendInfo : SystemMessage
    {
        public AddFriendInfo()
        {
            SystemType = "friendRequest";
            MessageType = "SYSTEM";
        }

        public string Description { get; set; } = string.Empty;

        public override string ToJson()
        {
            var requestData = new
            {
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