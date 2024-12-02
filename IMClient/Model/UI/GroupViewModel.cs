using CommunityToolkit.Mvvm.ComponentModel;

namespace IMClient.Model.UI
{
    public partial class GroupViewModel : ChatParticipantViewModel
    {
        [ObservableProperty]
        private bool isCreator;

        [ObservableProperty]
        private int memberCount;

        [ObservableProperty]
        private bool isJoined;

        [ObservableProperty]
        private string buttonText = string.Empty;

        public string? Creator { get; set; } = null;
    }
}
