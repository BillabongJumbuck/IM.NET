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
        private readonly HttpClient _httpClient;
        private readonly FriendNotificationViewModel _friendNotificationViewModel;

        [ObservableProperty]
        private ObservableCollection<FriendViewModel> friendsList = new();

        [ObservableProperty]
        private object? currentView; // 当前视图（用于切换显示的内容）

        [ObservableProperty]
        private FriendViewModel? selectedFriend; // 当前选中的好友

        [ObservableProperty]
        private string searchContent = string.Empty;
        
        public ContactsPageViewModel()
        {
            _friendRepository = new FriendCacheRepository();
            _httpClient = new HttpClient();
            _friendNotificationViewModel = new FriendNotificationViewModel();
            _ = LoadFriendsAsync();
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

        [RelayCommand]
        private void ShowFriendDetails()
        {
            if (SelectedFriend != null)
            {
                var viewModel = new FriendDetailsViewModel(SelectedFriend);
                CurrentView = new FriendDetailsView { DataContext = viewModel };
            }
        }

        private async Task LoadFriendsAsync()
        {
            try
            {
                string userId = User.UserId ?? throw new InvalidOperationException("用户ID不能为空");
                
                // 1. 从数据库加载好友列表
                var cachedFriends = await _friendRepository.GetCachedFriendsAsync(userId);
                UpdateUIFriendsList(cachedFriends);

                // 2. 从服务器获取最新好友列表
                await UpdateFriendsFromServer(userId, cachedFriends);
            }
            catch (Exception ex)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"加载好友列表失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
        }

        private async Task UpdateFriendsFromServer(string userId, List<FriendDataBase> cachedFriends)
        {
            try
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(new { UserId = userId }), 
                    Encoding.UTF8, 
                    "application/json");

                var response = await _httpClient.PostAsync(
                    $"{NetWorkConfig.BaseUrl}/user/query/contacts", 
                    content);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var contactsResponse = JsonSerializer.Deserialize<ContactsResponse>(result);

                    if (contactsResponse?.Code == "0000" && contactsResponse.Data != null)
                    {
                        var serverFriends = contactsResponse.Data.Friends;
                        var needsUpdate = false;

                        // 比较并更新好友列表
                        var updatedFriends = new List<FriendDataBase>();
                        foreach (var serverFriend in serverFriends)
                        {
                            var cachedFriend = cachedFriends.FirstOrDefault(f => f.FriendId == serverFriend.UserId);
                            
                            if (cachedFriend == null || 
                                cachedFriend.FriendName != serverFriend.UserName || 
                                cachedFriend.FriendAvatar != serverFriend.Avatar)
                            {
                                needsUpdate = true;
                                updatedFriends.Add(new FriendDataBase
                                {
                                    UserId = userId,
                                    FriendId = serverFriend.UserId,
                                    FriendName = serverFriend.UserName,
                                    FriendAvatar = serverFriend.Avatar,
                                    LastUpdateTime = DateTime.Now
                                });
                            }
                        }

                        if (needsUpdate)
                        {
                            // 更新数据库
                            await _friendRepository.CacheFriendsAsync(userId, updatedFriends);
                            
                            // 更新UI
                            var allFriends = await _friendRepository.GetCachedFriendsAsync(userId);
                            UpdateUIFriendsList(allFriends);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"更新好友列表失败: {ex.Message}");
            }
        }

        private void UpdateUIFriendsList(List<FriendDataBase> friends)
        {
            Application.Current.Dispatcher.BeginInvoke(() =>
            {
                FriendsList.Clear();
                foreach (var friend in friends)
                {
                    FriendsList.Add(new FriendViewModel
                    {
                        FriendId = friend.FriendId,
                        Name = friend.FriendName,
                        Avatar = friend.FriendAvatar ?? string.Empty,
                        IsFriend = true,
                        ButtonText = "已是好友"
                    });
                }

                if (FriendsList.Count > 0)
                {
                    SelectedFriend = FriendsList[0];
                }
            });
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
        private async Task ShowFriends()
        {
            try
            {
                string userId = User.UserId ?? throw new InvalidOperationException("用户ID不能为空");

                // 1. 从数据库加载好友列表
                var cachedFriends = await _friendRepository.GetCachedFriendsAsync(userId);
                UpdateUIFriendsList(cachedFriends);

                // 2. 从服务器获取最新好友列表
                await UpdateFriendsFromServer(userId, cachedFriends);
            }
            catch (Exception ex)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    MessageBox.Show($"加载好友列表失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
        }

        [RelayCommand]
        private void ShowGroups()
        {

        }
    }
}

