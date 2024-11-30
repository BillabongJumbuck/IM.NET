using CommunityToolkit.Mvvm.ComponentModel;

namespace IMClient.Model.UI
{
    public partial class GroupViewModel : ChatParticipantViewModel
    {
        [ObservableProperty]
        private string groupId = string.Empty;
    }
}
