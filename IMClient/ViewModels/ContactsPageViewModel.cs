using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.View;
using IMClient.Model;
using IMClient.Model.UI;
using IMClient.Cache.Repositories;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Diagnostics;
using IMClient.Model.DTO;
using IMClient.Model.DataBase;
using IMClient.Config;

namespace IMClient.ViewModels
{
    public partial class ContactsPageViewModel : ObservableObject
    {
        private readonly FriendCacheRepository _friendRepository;
        
        private readonly FriendNotificationViewModel _friendNotificationViewModel;

        [ObservableProperty]
        private ObservableCollection<FriendViewModel> friendsList = new();

        [ObservableProperty]
        public object? currentView; // 当前视图（用于切换显示的内容）

        [ObservableProperty]
        private object? friendsOrGroupsList; 


        [ObservableProperty]
        private string searchContent = string.Empty;
        
        public ContactsPageViewModel()
        {
            _friendRepository = new FriendCacheRepository();
            _friendNotificationViewModel = new FriendNotificationViewModel();

            ShowFriends();
        }
        
        [RelayCommand]
        private void InitiateGroupChat()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var window = new InitiateGroupChatWindow();
                window.ShowDialog();
            });
        }

        [RelayCommand]
        private void AddFriend()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var window = new AddFriendWindow();
                window.ShowDialog();
            });
        }

        [RelayCommand]
        public void CheckFriendNotification()
        {
            CurrentView = new FriendNotificationView { DataContext = _friendNotificationViewModel };
        }

        public async Task AddFriendAccept(string userId, FriendViewModel friendViewModel)
        {
            // 添加到UI
            FriendsList.Add(friendViewModel);
            // 从数据库加载好友列表
            var cachedFriends = await _friendRepository.GetCachedFriendsAsync(userId);
            cachedFriends.Add(new FriendDataBase
            {
                UserId = userId,
                FriendId = friendViewModel.FriendId,
                FriendName = friendViewModel.Name,
                FriendAvatar = friendViewModel.Avatar,
                LastUpdateTime = DateTime.Now
            });
            // 更新数据库
            await _friendRepository.CacheFriendsAsync(userId, cachedFriends);
        }
        // 返回好友通知ViewModel
        public FriendNotificationViewModel GetFriendNotificationViewModel()
        {
            return _friendNotificationViewModel;
        }
        public void Dispose()
        {
            _friendRepository?.Dispose();
        }

        [RelayCommand]
        private void ShowFriends()
        {
            var friendsListViewModel = new ContactsPageFriendsListViewModel(FriendsList);

            // 订阅事件
            friendsListViewModel.CurrentViewChanged += HandleCurrentViewChanged;

            FriendsOrGroupsList = new ContactsPageFriendsList { DataContext = friendsListViewModel };
        }

        [RelayCommand]
        private void ShowGroups()
        {
            //仅测试用
            ObservableCollection<FriendViewModel> testGroups = new ObservableCollection<FriendViewModel>();
            testGroups.Add(new FriendViewModel { Avatar = "", FriendId = "", Name = "群聊1" });
            testGroups.Add(new FriendViewModel { Avatar = "", FriendId = "", Name = "群聊2" });
            testGroups.Add(new FriendViewModel { Avatar = "", FriendId = "", Name = "群聊3" });

            var groupsListViewModel = new ContactsPageGroupsListViewModel(testGroups);

            FriendsOrGroupsList = new ContactsPageGroupsList { DataContext = groupsListViewModel };
        }

        // 处理事件
        private void HandleCurrentViewChanged(object newView)
        {
            CurrentView = newView;
        }
    }
}

