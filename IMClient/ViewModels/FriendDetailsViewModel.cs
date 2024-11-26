using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Model.UI;
using System.Windows;
using IMClient.View;

namespace IMClient.ViewModels
{
    public partial class FriendDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string avatar = string.Empty;

        [ObservableProperty]
        private string friendId = string.Empty;

        private readonly FriendViewModel _friend;
        private readonly INavigationService _navigationService;

        public FriendDetailsViewModel(FriendViewModel friend, INavigationService navigationService)
        {
            _friend = friend;
            _navigationService = navigationService;
            Name = friend.Name;
            Avatar = friend.Avatar;
            FriendId = friend.FriendId;
        }

        [RelayCommand]
        private void SendMessage()
        {
            // 获取 ChatPage 的单例 ViewModel
            var chatViewModel = ChatPage.GetViewModel();
            
            if (chatViewModel != null)
            {
                // 查找是否已存在该好友的聊天项
                var existingFriend = chatViewModel.FriendsList
                    .FirstOrDefault(f => f.FriendId == _friend.FriendId);

                if (existingFriend == null)
                {
                    // 如果不存在，创建新的聊天项
                    var newFriend = new FriendViewModel
                    {
                        FriendId = _friend.FriendId,
                        Name = _friend.Name,
                        Avatar = _friend.Avatar,
                        LastMessage = string.Empty,
                        LastMessageTime = string.Empty,
                        UnreadCount = 0
                    };
                    chatViewModel.FilteredFriends.Add(newFriend);
                    chatViewModel.SelectedFriend = newFriend;
                }
                else
                {
                    // 如果存在，直接选中
                    chatViewModel.SelectedFriend = existingFriend;
                }

                // 导航到聊天页面
                _navigationService.NavigateTo("/View/ChatPage.xaml");
            }
        }

        [RelayCommand]
        private void DeleteFriend()
        {
            var result = MessageBox.Show(
                $"确定要删除好友 {Name} 吗？", 
                "删除好友", 
                MessageBoxButton.YesNo, 
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // TODO: 实现删除好友的逻辑
                MessageBox.Show("删除好友功能待实现");
            }
        }
    }
}
