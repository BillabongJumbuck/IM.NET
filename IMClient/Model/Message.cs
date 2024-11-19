using System.Text.Json;

namespace IMClient.Model
{
    public class Message
    {

        public string SenderId { get; set; } = null!;
        public string SenderName { get; set; } = null!;
        public string ReceiverId { get; set; } = null!;
        public string Content { get; set; } = null!;
        public bool IsRead { get; set; } = false;
        public string Type { get; set; } = null!;
        
        public DateTime Timestamp { get; set; }

        // 转换为json字符串
        public string ToJson(){
            return JsonSerializer.Serialize(this);
        }
    }

    
}
