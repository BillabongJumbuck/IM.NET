using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMClient.Model.Message
{
    public class GroupChatMessage:ChatMessage
    {
        //群组ID
        public string GroupId { get; set; } = null!;

        public string GroupAvatar { get; set; } = null;
        public GroupChatMessage()
        {
            ChatType = "group";   
        }
    }
}
