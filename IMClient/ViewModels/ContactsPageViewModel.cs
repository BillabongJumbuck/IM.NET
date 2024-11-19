using System;
using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.View;

namespace IMClient.ViewModels
{
    public partial class ContactsPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Friend> friendsList = new();

        [ObservableProperty]
        private object? currentView; // 当前视图（用于切换显示的内容）

        [ObservableProperty]
        private Friend? selectedFriend; // 当前选中的好友

        [RelayCommand]
        private void AddFriend()
        {
            // 弹出添加好友窗口
            AddFriendWindow addFriendWindow = new AddFriendWindow();
            addFriendWindow.ShowDialog();
        }

        [RelayCommand]
        private void CheckFriendNotification()
        {
            // 创建好友通知视图并绑定 ViewModel
            var viewModel = new FriendNotificationViewModel();
            CurrentView = new FriendNotificationView { DataContext = viewModel };
        }

        [RelayCommand]
        private void ShowFriendDetails()
        {
            // 创建好友详情视图和绑定数据
            var viewModel = new FriendDetailsViewModel(selectedFriend);
            CurrentView = new FriendDetailsView { DataContext = viewModel };
        }


        public ContactsPageViewModel()
        {
            // 默认显示好友列表
            CurrentView = null;

            // 模拟好友列表数据
            FriendsList.Add(new Friend
            {
                Name = "喻子豪",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                IsFriend = true
            });
            FriendsList.Add(new Friend
            {
                Name = "喻子豪二号",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                IsFriend = true
            });
        }
    }

    // 好友列表项模型
    public class Friend
    {
        public string? Name { get; set; }
        public string? Avatar { get; set; }
        public bool? IsFriend { get; set; }
    }
}
