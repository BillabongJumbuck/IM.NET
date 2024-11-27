using System.Text.Json;

namespace IMClient.Model.Message
{
    public class AddFriendRequest : ReqSystemMessage
    {
        public override string SystemType => "AddFriendRequest";
        
        public string Description { get; set; } = string.Empty;
        

        public override string ToJson()
        {
            var requestData = new
            {
                MessageId,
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