using System.Text.Json;

namespace IMClient.Model;

public class AddFriendResponse : SystemMessage
{
    public AddFriendResponse()
    {
        SystemType = "friendResponse";
    }
    public bool Accepted { get; set; }

    public override string ToJson()
    {
        var responseData = new
        {
            MessageType,
            SystemType,
            SenderId,
            SenderName,
            ReceiverId,
            Content,
            Accepted
        };
        return JsonSerializer.Serialize(responseData);
    }
}