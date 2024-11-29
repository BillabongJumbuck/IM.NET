using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.View;
using IMClient.Model.UI;
using IMClient.Cache.Repositories;
using IMClient.Model;
using IMClient.Model.DataBase;
using IMClient.Model.DTO;

namespace IMClient.ViewModels
{
    public partial class ContactsPageViewModel : ObservableObject
    {
        private readonly FriendCacheRepository _friendRepository;

        private readonly FriendNotificationViewModel _friendNotificationViewModel;

        [ObservableProperty] private object? currentView; // 当前视图（用于切换显示的内容）

        [ObservableProperty] private object? friendsOrGroupsList;

        [ObservableProperty] private string searchContent = string.Empty;

        private readonly ContactsPageFriendsListViewModel _friendsListViewModel;

        private readonly ContactsPageGroupsListViewModel _groupsListViewModel;

        public ContactsPageViewModel()
        {
            _friendRepository = FriendCacheRepository.Instance;
            _friendNotificationViewModel = new FriendNotificationViewModel();
            _friendsListViewModel = new ContactsPageFriendsListViewModel();
            _groupsListViewModel = new ContactsPageGroupsListViewModel();

            _friendsListViewModel.CurrentViewChanged += HandleCurrentViewChanged;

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
            _friendsListViewModel.FriendsList.Add(friendViewModel);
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
            // 更新User
            User.FriendList?.Add(new FriendDto
            {
                UserId = friendViewModel.FriendId, UserName = friendViewModel.Name, Avatar = friendViewModel.Avatar
            });
        }

        // 返回好友通知ViewModel
        public FriendNotificationViewModel GetFriendNotificationViewModel()
        {
            return _friendNotificationViewModel;
        }

        [RelayCommand]
        private void ShowFriends()
        {
            FriendsOrGroupsList = new ContactsPageFriendsList { DataContext = _friendsListViewModel };
        }

        [RelayCommand]
        private void ShowGroups()
        {
            //仅测试用
            ObservableCollection<FriendViewModel> testGroups = new ObservableCollection<FriendViewModel>();
            testGroups.Add(new FriendViewModel { Avatar = "", FriendId = "", Name = "群聊1" });
            testGroups.Add(new FriendViewModel { Avatar = "", FriendId = "", Name = "群聊2" });
            testGroups.Add(new FriendViewModel { Avatar = "", FriendId = "", Name = "群聊3" });

            _groupsListViewModel.GroupsList = testGroups;

            FriendsOrGroupsList = new ContactsPageGroupsList { DataContext = _groupsListViewModel };
        }

        // 处理事件
        private void HandleCurrentViewChanged(object newView)
        {
            CurrentView = newView;
        }
    }
}