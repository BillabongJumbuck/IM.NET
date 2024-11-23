using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Model;
using IMClient.WebSocketService;
using System.Text.Json;
using System.Net.Http;
using System.Net.Http.Json;
using IMClient.Config;

namespace IMClient.ViewModels
{
    public partial class FriendNotificationViewModel : ObservableObject
    {
        private readonly HttpClient _httpClient;

        [ObservableProperty]
        private ObservableCollection<FriendNotification> notificationList = new();

        // 添加一个属性用于存储当前用户发出的好友申请
        private HashSet<string> pendingRequests = new();

        public FriendNotificationViewModel()
        {
            _httpClient = new HttpClient();
            WebSocketConnection.OnMessageReceived += OnMessageReceived;
        }

        private void OnMessageReceived(BaseMessage message)
        {
            if (message is AddFriendInfo friendRequest)
            {
                App.Current.Dispatcher.BeginInvoke(() =>
                {
                    NotificationList.Insert(0, new FriendNotification
                    {
                        Name = friendRequest.SenderName,
                        Avatar = friendRequest.SenderAvatar,
                        SenderId = friendRequest.SenderId,
                        Action = "请求加为好友",
                        Time = DateTime.Now.ToString("yyyy/MM/dd"),
                        Message = $"留言：{friendRequest.Description}",
                        Status = "待处理"
                    });
                });
            }
            else if (message is SystemMessage systemMessage && 
                     systemMessage.SystemType == "friendResponse")
            {
                // 处理好友请求响应
                App.Current.Dispatcher.BeginInvoke(() =>
                {
                    var notification = NotificationList.FirstOrDefault(n => 
                        n.SenderId == systemMessage.SenderId && 
                        n.Status == "等待验证");

                    if (notification != null)
                    {
                        notification.Status = systemMessage.Content.Contains("同意") ? 
                            "对方已同意" : "对方已拒绝";
                    }
                });
            }
        }

        [RelayCommand]
        private async Task AcceptFriendRequest(FriendNotification notification)
        {
            await HandleFriendRequest(notification, true);
        }

        [RelayCommand]
        private async Task RejectFriendRequest(FriendNotification notification)
        {
            await HandleFriendRequest(notification, false);
        }

        private async Task HandleFriendRequest(FriendNotification notification, bool accept)
        {
            try
            {
                // 构造请求体
                var response = new AddFriendResponse
                {
                    SystemType = "friendResponse",
                    MessageType = "SYSTEM",
                    SenderId = User.UserId,
                    SenderName = User.UserName,
                    ReceiverId = notification.SenderId,
                    Accepted = accept,
                    Content = accept ? 
                        $"{User.UserName} 同意了您的好友请求" : 
                        $"{User.UserName} 拒绝了您的好友请求"
                };

                // 发送HTTP POST请求
                var httpResponse = await _httpClient.PostAsJsonAsync(
                    $"{NetWorkConfig.BaseUrl}/friend/response", 
                    response
                );

                if (httpResponse.IsSuccessStatusCode)
                {
                    // 更新UI状态
                    notification.Status = accept ? "已同意" : "已拒绝";

                    // 如果接受请求且成功，触发好友列表刷新
                    if (accept)
                    {
                        // 可以通过事件或消息总线通知ContactsPage刷新
                        // MessengerInstance.Send(new RefreshFriendsListMessage());
                    }
                }
                else
                {
                    var error = await httpResponse.Content.ReadFromJsonAsync<ErrorResponse>();
                    throw new Exception(error?.Message ?? "处理好友请求失败");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"处理好友请求失败：{ex.Message}");
                // 可能需要回滚UI状态
                notification.Status = "待处理";
            }
        }

        private void UpdateNotification(FriendNotification notification)
        {
            if (notification != null)
            {
                // 确保所有属性都有默认值
                notification.Name = notification.Name ?? string.Empty;
                notification.Avatar = notification.Avatar ?? string.Empty;
                notification.SenderId = notification.SenderId ?? string.Empty;
            }
        }

        // 在添加通知之前调用 UpdateNotification
        public void AddNotification(string name, string avatar, string senderId)
        {
            NotificationList.Insert(0, new FriendNotification
            {
                Name = name ?? string.Empty,
                Avatar = avatar ?? string.Empty,
                SenderId = senderId ?? string.Empty,
                Action = "好友申请",
                Time = DateTime.Now.ToString("yyyy/MM/dd"),
                Message = "我：很高兴认识你",
                Status = "等待验证"
            });
        }

        // 如果需要使用现有的 FriendNotification 对象
        public void AddNotification(FriendNotification notification)
        {
            if (notification == null) return;

            var newNotification = new FriendNotification
            {
                Name = notification.Name ?? string.Empty,
                Avatar = notification.Avatar ?? string.Empty,
                SenderId = notification.SenderId ?? string.Empty,
                Action = notification.Action ?? "好友申请",
                Time = notification.Time ?? DateTime.Now.ToString("yyyy/MM/dd"),
                Message = notification.Message ?? string.Empty,
                Status = notification.Status ?? "等待验证"
            };

            NotificationList.Insert(0, newNotification);
        }
    }

    public partial class FriendNotification : ObservableObject
    {
        [ObservableProperty]
        private string? name;

        [ObservableProperty]
        private string? avatar;

        [ObservableProperty]
        private string? action;

        [ObservableProperty]
        private string? time;

        [ObservableProperty]
        private string? message;

        [ObservableProperty]
        private string? status;

        [ObservableProperty]
        private string? senderId;
    }

    // 添加好友响应的消息类
    public class AddFriendResponse : SystemMessage
    {
        public bool Accepted { get; set; }
        public new string SenderName { get; set; } = string.Empty;

        public override string ToJson()
        {
            var responseData = new
            {
                MessageType,
                SystemType,
                SenderId,
                SenderName,
                ReceiverId,
                Content,
                Accepted
            };
            return JsonSerializer.Serialize(responseData);
        }
    }

    // 用于解析错误响应
    public class ErrorResponse
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    // API配置类（需要根据实际情况配置）
    public static class ApiConfig
    {
        public static string BaseUrl { get; set; } = "http://your-api-base-url";
    }
}
