using CommunityToolkit.Mvvm.ComponentModel;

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
