using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Text;
using IMClient.Model;
using System.Text.Json;
using System.Net.Http; 
using IMClient.Config;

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
                    // 更新好友状态和按钮文本
                    friend.IsFriend = true;
                    friend.ButtonText = "已申请";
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
                ErrorMessage = "添加好友失败，请稍后重试";
            }
        }
    }
}
