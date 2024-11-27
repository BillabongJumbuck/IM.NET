namespace IMClient.Model.Message;

public abstract class ResSystemMessage : SystemMessage
{
    public bool Accepted { get; set; }
    
    public string RequestMessageId { get; set; } = null!;
}