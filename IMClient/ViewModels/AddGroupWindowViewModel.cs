using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Config;
using IMClient.Model;
using IMClient.Model.UI;

namespace IMClient.ViewModels
{
    public partial class AddGroupWindowViewModel : ObservableObject
    {
        private readonly HttpClient _httpClient;

        [ObservableProperty] private string searchText = string.Empty;

        [ObservableProperty] private ObservableCollection<GroupViewModel> groupsList = new();

        [ObservableProperty] private string errorMessage = string.Empty;

        [ObservableProperty] private bool hasError;

        public AddGroupWindowViewModel()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(NetWorkConfig.BaseUrl)
            };
            PropertyChanged += AddGroupWindowViewModel_PropertyChanged;
        }

        private async void AddGroupWindowViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(SearchText))
            {
                Debug.WriteLine($"SearchText changed: {SearchText}, Length: {SearchText.Length}");

                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    Debug.WriteLine("Triggering group search...");
                    await SearchGroup(SearchText);
                }
                else
                {
                    GroupsList.Clear();
                    HasError = false;
                    ErrorMessage = "";
                }
            }
        }

        private async Task SearchGroup(string searchText)
        {
            //try
            //{
            //     HasError = false;
            //     ErrorMessage = string.Empty;
            //     GroupsList.Clear();

            //     var requestData = new { GroupId = searchText };
            //     var jsonContent = JsonSerializer.Serialize(requestData);
            //     var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            //     var response = await _httpClient.PostAsync("/group/query/groupinfo", content);
            //     var jsonResponse = await response.Content.ReadAsStringAsync();

            //     var apiResponse = JsonSerializer.Deserialize<ApiResponse>(jsonResponse);

            //     if (apiResponse == null)
            //     {
            //         HasError = true;
            //         ErrorMessage = "服务器响应异常";
            //         return;
            //     }

            //     switch (apiResponse.Code)
            //     {
            //         case "0000":
            //             if (apiResponse.Data != null)
            //             {
            //                 var group = new GroupViewModel
            //                 {
            //                     Id = searchText,
            //                     Name = apiResponse.Data.GroupName,
            //                     Avatar = apiResponse.Data.Avatar,
            //                     MemberCount = apiResponse.Data.MemberCount,
            //                     IsJoined = false,
            //                     ButtonText = "加入群组"
            //                 };
            //                 GroupsList.Add(group);
            //             }
            //             break;

            //         case "1102":
            //             HasError = true;
            //             ErrorMessage = "群组不存在";
            //             break;

            //         default:
            //             HasError = true;
            //             ErrorMessage = apiResponse.Message;
            //             break;
            //     }
            // }
            // catch (Exception ex)
            // {
            //     HasError = true;
            //     ErrorMessage = $"搜索失败：{ex.Message}";
            //     Debug.WriteLine($"搜索失败：{ex}");
            // }
        }

        [RelayCommand]
        private async Task JoinGroup(GroupViewModel group)
        {
            try
            {
                // var requestData = new
                // {
                //     userId = User.UserId,
                //     groupId = group.Id,
                //     message = "请求加入群组"
                // };

                // var jsonContent = JsonSerializer.Serialize(requestData);
                // var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                // var response = await _httpClient.PostAsync("/group/join", content);
                // var jsonResponse = await response.Content.ReadAsStringAsync();
                // var apiResponse = JsonSerializer.Deserialize<ApiResponse>(jsonResponse);

                // if (apiResponse?.Code == "0000")
                // {
                //     HasError = false;
                //     ErrorMessage = string.Empty;
                //     group.IsJoined = true;
                //     group.ButtonText = "已申请";

                //     // 更新群组通知
                //     var contactsViewModel = ChatWindowViewModel.Instance.GetContactsViewModel();
                //     var groupNotificationViewModel = contactsViewModel?.GetGroupNotificationViewModel();

                //     groupNotificationViewModel?.AddGroupRequest(new GroupNotification
                //     {
                //         Name = group.Name,
                //         Avatar = group.Avatar,
                //         GroupId = group.Id,
                //         Action = "群组申请",
                //         Time = DateTime.Now.ToString("yyyy/MM/dd"),
                //         Message = "我：请求加入群组",
                //         Status = "等待验证",
                //         RequestMessageId = String.Empty
                //     });
                //     contactsViewModel?.CheckGroupNotification();
                // }
                // else
                // {
                //     HasError = true;
                //     ErrorMessage = apiResponse?.Message ?? "加入群组失败";
                // }
            }
            catch (Exception ex)
            {
                HasError = true;
                ErrorMessage = $"加入群组失败：{ex.Message}";
            }
        }
    }
}
