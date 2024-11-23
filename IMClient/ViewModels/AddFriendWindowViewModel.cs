using System;
using System.Windows;  
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.Net.Http; 
using IMClient.Config;
using IMClient.View;  
using IMClient.Model;  // 修改为正确的命名空间
using IMClient.Model.UI;

namespace IMClient.ViewModels
{
    public partial class AddFriendWindowViewModel : ObservableObject
    {
        private readonly HttpClient _httpClient; 

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private FriendViewModel? searchResult;

        [ObservableProperty]
        private ObservableCollection<FriendViewModel> friendsList = new();  // 改用 FriendViewModel

        [ObservableProperty]
        private string errorMessage = string.Empty;

        [ObservableProperty]
        private bool hasError = false;

        public AddFriendWindowViewModel()
        {
            _httpClient = new HttpClient  
            {
                BaseAddress = new Uri(NetWorkConfig.BaseUrl)
            };
            this.PropertyChanged += AddFriendWindowViewModel_PropertyChanged;
        }

        private async void AddFriendWindowViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(SearchText))
            {
                // 添加调试输出
                System.Diagnostics.Debug.WriteLine($"SearchText changed: {SearchText}, Length: {SearchText.Length}");
                
                if (SearchText?.Length == 10)
                {
                    System.Diagnostics.Debug.WriteLine("Triggering search...");
                    await SearchFriend(SearchText);
                }
                else
                {
                    // 清空搜索结果和错误信息
                    FriendsList.Clear();
                    HasError = false;
                    ErrorMessage = "";
                }
            }
        }

        private async Task SearchFriend(string searchText)
        {
            try
            {
                HasError = false;
                ErrorMessage = string.Empty;
                FriendsList.Clear();

                var requestData = new { userId = searchText };
                var jsonContent = JsonSerializer.Serialize(requestData);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/user/query/userinfo", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                var apiResponse = JsonSerializer.Deserialize<ApiResponse>(jsonResponse);

                if (apiResponse == null)
                {
                    HasError = true;
                    ErrorMessage = "服务器响应异常";
                    return;
                }

                switch (apiResponse.Code)
                {
                    case "0000":
                        if (apiResponse.Data != null)
                        {
                            var friend = new FriendViewModel
                            {
                                Id = searchText,  // 添加 ID
                                Name = apiResponse.Data.UserName,
                                Avatar = apiResponse.Data.Avatar ?? "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/default.png",
                                IsFriend = false,
                                ButtonText = "添加好友"
                            };
                            FriendsList.Add(friend);
                        }
                        break;

                    case "1102":
                        HasError = true;
                        ErrorMessage = "用户不存在";
                        break;

                    default:
                        HasError = true;
                        ErrorMessage = apiResponse.Message ?? "未知错误";
                        break;
                }
            }
            catch (Exception ex)
            {
                HasError = true;
                ErrorMessage = $"搜索失败：{ex.Message}";
                System.Diagnostics.Debug.WriteLine($"搜索失败：{ex}");
            }
        }

        [RelayCommand]
        private async Task AddFriend(FriendViewModel friend)
        {
            try
            {
                var requestData = new
                {
                    senderId = User.UserId,
                    senderName = User.UserName,
                    senderAvatar = User.UserAvatar,
                    receiverId = friend.Id,  // 使用 friend.Id 而不是 SearchText
                    description = "很高兴认识你"
                };

                var jsonContent = JsonSerializer.Serialize(requestData);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/friend/add", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonSerializer.Deserialize<ApiResponse>(jsonResponse);

                if (apiResponse?.Code == "0000")
                {
                    HasError = false;
                    ErrorMessage = string.Empty;
                    friend.IsFriend = true;
                    friend.ButtonText = "已申请";

                    // 获取主窗口中的Frame
                    if (App.Current.MainWindow is ChatWindow mainWindow && 
                        mainWindow.MainFrame.Content is ContactsPage contactsPage &&
                        contactsPage.DataContext is ContactsPageViewModel contactsViewModel)
                    {
                        // 如果当前视图是好友通知视图，则添加通知
                        if (contactsViewModel.CurrentView is FriendNotificationView currentNotificationView &&
                            currentNotificationView.DataContext is FriendNotificationViewModel currentViewModel)
                        {
                            currentViewModel.NotificationList.Insert(0, new FriendNotification
                            {
                                Name = friend.Name,
                                Avatar = friend.Avatar,
                                SenderId = friend.Id,
                                Action = "好友申请",
                                Time = DateTime.Now.ToString("yyyy/MM/dd"),
                                Message = $"我：很高兴认识你",
                                Status = "等待验证"
                            });
                        }
                        // 如果不是，则创建新的通知视图
                        else
                        {
                            var newViewModel = new FriendNotificationViewModel();
                            newViewModel.NotificationList.Insert(0, new FriendNotification
                            {
                                Name = friend.Name,
                                Avatar = friend.Avatar,
                                SenderId = friend.Id,
                                Action = "好友申请",
                                Time = DateTime.Now.ToString("yyyy/MM/dd"),
                                Message = $"我：很高兴认识你",
                                Status = "等待验证"
                            });
                            
                            contactsViewModel.CurrentView = new FriendNotificationView 
                            { 
                                DataContext = newViewModel 
                            };
                        }
                    }
                }
                else
                {
                    HasError = true;
                    ErrorMessage = apiResponse?.Message ?? "添加好友失败";
                }
            }
            catch (Exception ex)
            {
                HasError = true;
                ErrorMessage = $"添加好友失败：{ex.Message}";
            }
        }
    }
}
