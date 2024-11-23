using CommunityToolkit.Mvvm.ComponentModel;
using IMClient.Model.UI;

namespace IMClient.ViewModels
{
    public partial class FriendDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        private FriendViewModel? selectedFriend;

        [ObservableProperty]
        private string? name;

        [ObservableProperty]
        private string? avatar;

        [ObservableProperty]
        private string? remarks;

        public FriendDetailsViewModel(FriendViewModel friend)
        {
            Name = friend.Name;
            Avatar = friend.Avatar;
            Remarks = "这是好友的备注信息（可自定义）";
        }
    }
}
