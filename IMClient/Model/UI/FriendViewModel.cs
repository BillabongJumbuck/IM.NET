using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using IMClient.Model.Message;

namespace IMClient.Model.UI
{
    public partial class FriendViewModel : ChatParticipantViewModel
    {
        [ObservableProperty]
        private bool isFriend;

        [ObservableProperty]
        private string buttonText = string.Empty;
    }
}
