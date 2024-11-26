namespace IMClient.Model
{
    public class SystemMessage : BaseMessage
    {
        public string SystemType { get; set; } = "notification"; 

        public override string MessageType { get; set; } = "SYSTEM";
    }
}
