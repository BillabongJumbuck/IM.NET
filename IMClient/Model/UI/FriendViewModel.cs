using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using IMClient.Model.Message;

namespace IMClient.Model.UI
{
    public partial class FriendViewModel : ObservableObject
    {
        [ObservableProperty]
        private string id = string.Empty;

        [ObservableProperty]
        private string avatar = string.Empty;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string lastMessage = string.Empty;

        [ObservableProperty]
        private string lastMessageTime = string.Empty;

        [ObservableProperty]
        private string friendId = string.Empty;

        [ObservableProperty]
        private int unreadCount;

        [ObservableProperty]
        private bool isFriend;

        [ObservableProperty]
        private string buttonText = string.Empty;

        [ObservableProperty]
        private ObservableCollection<ChatMessage> chatHistory = new();
    }
}
