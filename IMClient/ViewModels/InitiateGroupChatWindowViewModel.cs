using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Cache.Repositories;
using IMClient.Model;
using IMClient.Model.DataBase;
using IMClient.Model.UI;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Windows;

namespace IMClient.ViewModels
{
    public partial class InitiateGroupChatWindowViewModel : ObservableObject
    {
        private readonly FriendCacheRepository _friendRepository;

        // 好友列表（所有好友）
        [ObservableProperty]
        private ObservableCollection<FriendViewModel> friends = new();

        // 已选中的好友列表
        [ObservableProperty]
        private ObservableCollection<FriendViewModel> selectedFriends = new();

        // 搜索关键字
        [ObservableProperty]
        private string ? searchText;


        public string SelectedFriendsNumText => $"已添加 {SelectedFriends.Count} 个好友";

        // 过滤后的好友列表
        [ObservableProperty]
        private ObservableCollection<FriendViewModel> filteredFriends = new();
        public InitiateGroupChatWindowViewModel()
        {
            _friendRepository = new FriendCacheRepository();
            _ = LoadFriendsAsync();
            FilteredFriends = new ObservableCollection<FriendViewModel>(Friends);

            SelectedFriends.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(SelectedFriendsNumText));
            };
        }


        private async Task LoadFriendsAsync()
        {
            try
            {
                string userId = User.UserId ?? throw new InvalidOperationException("用户ID不能为空");

                // 1. 从数据库加载好友列表
                var cachedFriends = await _friendRepository.GetCachedFriendsAsync(userId);
                UpdateFriendsList(cachedFriends);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载好友列表失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateFriendsList(List<FriendDataBase> friends)
        {
                Friends.Clear();
                foreach (var friend in friends)
                {
                Friends.Add(new FriendViewModel
                    {
                        FriendId = friend.FriendId,
                        Name = friend.FriendName,
                        Avatar = friend.FriendAvatar ?? string.Empty,
                    });
                }
        }

        // TODO:
        [RelayCommand]
        private void CreatedGroup()
        {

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

        partial void OnSearchTextChanged(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                FilteredFriends = new ObservableCollection<FriendViewModel>(Friends);
            }
            else
            {
                FilteredFriends = new ObservableCollection<FriendViewModel>(
                    Friends.Where(f => f.Name.Contains(value))
                );
            }
        }

    }
}
