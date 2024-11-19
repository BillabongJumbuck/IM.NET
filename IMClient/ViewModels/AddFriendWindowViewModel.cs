using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IMClient.Model;
using System.Text.Json;
using System.Net.Http;  // 添加这个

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
            _httpClient = new HttpClient  // 初始化 HttpClient
            {
                BaseAddress = new Uri("http://127.0.0.1:8080")
            };
            // FriendsList.Add(new Friend
            // {
            //     Name = "喻子豪",
            //     Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
            //     IsFriend = true,
            // });
            // FriendsList.Add(new Friend
            // {
            //     Name = "喻子豪二号",
            //     Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
            //     IsFriend = false,
            // });

            // 监听 SearchText 的变化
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
                System.Diagnostics.Debug.WriteLine($"Searching for user: {searchText}");
                
                // 重置错误状态
                HasError = false;
                ErrorMessage = "";
                FriendsList.Clear();

                var requestData = new { userId = searchText };
                var jsonContent = JsonSerializer.Serialize(requestData);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                System.Diagnostics.Debug.WriteLine("Sending request...");
                var response = await _httpClient.PostAsync("/user/query/userinfo", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"Response received: {jsonResponse}");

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
                            System.Diagnostics.Debug.WriteLine($"Added user to list: {apiResponse.Data.UserName}");
                        }
                        break;

                    case "1102":
                        HasError = true;
                        ErrorMessage = "用户不存在";
                        System.Diagnostics.Debug.WriteLine("User not found");
                        break;

                    default:
                        HasError = true;
                        ErrorMessage = apiResponse.Message ?? "未知错误";
                        System.Diagnostics.Debug.WriteLine($"Error: {ErrorMessage}");
                        break;
                }
            }
            catch (Exception ex)
            {
                HasError = true;
                ErrorMessage = "搜索失败，请稍后重试";
                System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
            }
        }
    }
}
