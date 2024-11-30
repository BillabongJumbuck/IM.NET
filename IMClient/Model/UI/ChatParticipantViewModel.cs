using CommunityToolkit.Mvvm.ComponentModel;
using IMClient.Model.Message;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMClient.Model.UI
{
    public abstract partial class ChatParticipantViewModel : ObservableObject
    {
        [ObservableProperty]
        private string id = string.Empty;  // ID可以是好友ID或者群聊ID

        [ObservableProperty]
        private string avatar = string.Empty;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string lastMessage = string.Empty;

        [ObservableProperty]
        private string lastMessageTime = string.Empty;

        [ObservableProperty]
        private int unreadCount;

        [ObservableProperty]
        private ObservableCollection<ChatMessage> chatHistory = new();
    }

}
