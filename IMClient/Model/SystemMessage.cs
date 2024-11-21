using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMClient.Model
{
    public class SystemMessage : BaseMessage
    {
        public string SystemType { get; set; } = "notification"; 

        public override string MessageType { get; set; } = "SYSTEM";
    }
}
