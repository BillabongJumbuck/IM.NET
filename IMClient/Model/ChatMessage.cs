using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMClient.Model
{
    public class ChatMessage : BaseMessage
    {
        // Chat 类型：private (私聊) 或 group (群聊)
        public string ChatType { get; set; } = "private";

        // 内容类型：text, image, file 等
        public string ContentType { get; set; } = "text";

        // 消息类型（固定为 "CHAT"）
        public override string MessageType { get; set; } = "CHAT";

        public static string ? ReceiverAvatar { get; set; }=User.UserAvatar;
    }
}
