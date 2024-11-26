using System.Text.Json;

namespace IMClient.Model
{
    public class AddFriendRequest : SystemMessage
    {
        public AddFriendRequest()
        {
            SystemType = "friendRequest";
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