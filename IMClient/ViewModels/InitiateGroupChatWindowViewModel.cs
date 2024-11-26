using CommunityToolkit.Mvvm.ComponentModel;
using IMClient.Model.UI;
using System.Collections.ObjectModel;
using System.Linq;

namespace IMClient.ViewModels
{
    public partial class InitiateGroupChatWindowViewModel : ObservableObject
    {
        // 好友列表（所有好友）
        [ObservableProperty]
        private ObservableCollection<FriendViewModel> friends = new();

        // 已选中的好友列表
        [ObservableProperty]
        private ObservableCollection<FriendViewModel> selectedFriends = new();

        public InitiateGroupChatWindowViewModel()
        {
            LoadFriends();
        }

        private void LoadFriends()
        {
            Friends = new ObservableCollection<FriendViewModel>
            {
                new FriendViewModel { Id = "1", Name = "章敢", Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg", IsFriend = true },
                new FriendViewModel { Id = "2", Name = "潘先鸣", Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg", IsFriend = true },
                new FriendViewModel { Id = "3", Name = "王思懿", Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg", IsFriend = true },
                new FriendViewModel { Id = "4", Name = "闪棋渊", Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg", IsFriend = true },
                new FriendViewModel { Id = "1", Name = "章敢", Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg", IsFriend = true },
                new FriendViewModel { Id = "2", Name = "潘先鸣", Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg", IsFriend = true },
                new FriendViewModel { Id = "5", Name = "郭秀峰", Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg", IsFriend = true }

            };
        }

        public void AddToSelectedFriends(FriendViewModel friend)
        {
            if (!SelectedFriends.Contains(friend))
            {
                SelectedFriends.Add(friend);
            }
        }

        public void RemoveFromSelectedFriends(FriendViewModel friend)
        {
            if (SelectedFriends.Contains(friend))
            {
                SelectedFriends.Remove(friend);
            }
        }

        public void UpdateSelection(FriendViewModel friend, bool isSelected)
        {
            if (isSelected)
            {
                AddToSelectedFriends(friend);
            }
            else
            {
                RemoveFromSelectedFriends(friend);
            }
        }
    }
}
