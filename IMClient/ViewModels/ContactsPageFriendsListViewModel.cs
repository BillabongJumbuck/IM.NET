using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Cache.Repositories;
using IMClient.Config;
using IMClient.Model;
using IMClient.Model.DataBase;
using IMClient.Model.DTO;
using IMClient.Model.UI;
using IMClient.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace IMClient.ViewModels
{
    public partial class ContactsPageFriendsListViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<FriendViewModel> friendsList;

        [ObservableProperty]
        private FriendViewModel? selectedFriend; // 当前选中的好友


        private readonly FriendCacheRepository _friendRepository;
        private readonly HttpClient _httpClient;

        public event Action<object>? CurrentViewChanged;
        public ContactsPageFriendsListViewModel(ObservableCollection<FriendViewModel> friendsList) 
        {
            _friendRepository = new FriendCacheRepository();
            _httpClient = new HttpClient();
            FriendsList = friendsList;
            _ = LoadFriendsAsync();
        }

        [RelayCommand]
        private void ShowFriendDetails()
        {
            if (SelectedFriend != null)
            {
                // 触发事件或逻辑以通知外部显示好友详情视图
                CurrentViewChanged?.Invoke(new FriendDetailsView
                {
                    DataContext = new FriendDetailsViewModel(SelectedFriend)
                });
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
    }
}
