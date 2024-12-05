using System.Text.Json.Serialization;

namespace IMClient.Model.Message
{
    [JsonConverter(typeof(SystemMessageJsonDerivedTypeConverter))]
    public abstract class SystemMessage : BaseMessage
    {
        public abstract string SystemType { get; } 
        
        public override string MessageType { get; set; } = "SYSTEM";
    }
}
