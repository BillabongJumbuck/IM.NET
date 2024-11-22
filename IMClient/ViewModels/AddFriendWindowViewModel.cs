using System;
using System.Windows;  // 添加这行以使用 Application
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Text;
using IMClient.Model;
using System.Text.Json;
using System.Net.Http; 
using IMClient.Config;
using IMClient.View;  // 添加 View 命名空间引用

namespace IMClient.ViewModels
{
    public partial class AddFriendWindowViewModel : ObservableObject
    {
        private readonly HttpClient _httpClient; 

        [ObservableProperty]
        private string searchText = "";

        [ObservableProperty]
        private ObservableCollection<Friend> friendsList = new();

        [ObservableProperty]
        private string errorMessage = "";  // 添加错误消息属性

        [ObservableProperty]
        private bool hasError = false;     // 添加错误状态属性

        public AddFriendWindowViewModel()
        {
            _httpClient = new HttpClient  
            {
                BaseAddress = new Uri(NetWorkConfig.BaseUrl)  // 使用配置的BaseUrl
            };
            // 添加属性变化事件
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
                // 重置错误状态
                HasError = false;
                ErrorMessage = "";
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
                            FriendsList.Add(new Friend
                            {
                                Name = apiResponse.Data.UserName,
                                Avatar = apiResponse.Data.Avatar ?? "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/default.png",
                                IsFriend = false,
                            });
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
                ErrorMessage = "搜索失败，请稍后重试";
            }
        }

        // 添加好友
        [RelayCommand]
        private async Task AddFriend(Friend friend)
        {
            try
            {
                var requestData = new
                {
                    senderId = User.UserId,
                    senderName = User.UserName,
                    senderAvatar = User.UserAvatar,
                    receiverId = SearchText,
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
                    ErrorMessage = "";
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
                                SenderId = SearchText,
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
                                SenderId = SearchText,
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
                ErrorMessage = $"添加好友失败：{ex.Message}";  // 使用异常信息
            }
        }
    }
}
