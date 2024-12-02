using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Model.Message;
using IMClient.Model.UI;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using IMClient.Model;
using IMClient.WebSocketService;

namespace IMClient.ViewModels
{
    public partial class GroupNotificationViewModel : ObservableObject
    {
        private readonly HttpClient _httpClient;
        
        [ObservableProperty] 
        private ObservableCollection<GroupNotification> notificationList = new();
        
        public GroupNotificationViewModel()
        {
            _httpClient = new HttpClient();
            WebSocketConnection.OnMessageReceived += OnMessageReceived;
        }

        // 接收到WebSocket消息时的处理方法
        private void OnMessageReceived(BaseMessage message)
        {
            if (message is JoinGroupRequest joinGroupRequest)
            {
                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    NotificationList.Insert(0, new GroupNotification
                    {
                        Name = joinGroupRequest.SenderName,
                        Avatar = joinGroupRequest.SenderAvatar,
                        SenderId = joinGroupRequest.SenderId,
                        Action = $"请求加入{joinGroupRequest.GroupName}群组",
                        GroupId = joinGroupRequest.GroupId,
                        Time = DateTime.Now.ToString("yyyy/MM/dd"),
                        Message = $"留言：{joinGroupRequest.Description}",
                        Status = "待处理",
                        RequestMessageId = joinGroupRequest.MessageId
                    });
                });
            }
            else if (message is JoinGroupResponse joinGroupResponse)
            {
                // 处理好友请求响应
                Application.Current.Dispatcher.BeginInvoke(() =>
                {
                    var notification = NotificationList.FirstOrDefault(n =>
                        n.SenderId == joinGroupResponse.SenderId &&
                        n.Status == "Pending");

                    if (notification != null)
                    {
                        notification.Status = joinGroupResponse.Content.Contains("同意") ? "对方已同意" : "对方已拒绝";

                        if (joinGroupResponse.Content.Contains("同意"))
                        {
                            // TODO:显示新群组
                            ChatWindowViewModel.Instance.GetContactsViewModel()?.JoinGroupAccept(
                                User.UserId ?? throw new InvalidOperationException(),
                                new GroupViewModel
                                {
                                    Id = joinGroupResponse.GroupId,
                                    Name = joinGroupResponse.GroupName,
                                    // Creator = joinGroupResponse.Creator,
                                    // Avatar = joinGroupResponse.Avatar
                                });
                        }
                    }
                });
            }
        }
        [RelayCommand]
        private async Task AcceptGroupRequest(GroupNotification notification)
        {
            try
            {
                var requestData = new
                {
                    MessageId = notification.RequestMessageId,
                    GroupId = notification.GroupId,
                    SenderId = notification.SenderId,
                    Status = "accepted"
                };

                var jsonContent = JsonSerializer.Serialize(requestData);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/group/handlerequest", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(jsonResponse);
                var root = document.RootElement;
                
                if (root.GetProperty("code").GetString() == "0000")
                {
                    notification.Status = "已同意";
                    MessageBox.Show("已同意加入群组请求", "提示");
                }
                else
                {
                    MessageBox.Show($"处理群组请求失败：{root.GetProperty("message").GetString()}", "错误");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"处理群组请求失败：{ex.Message}", "错误");
            }
        }
        
        // 将主动请求添加群组通知
        public void JoinGroupRequest(GroupNotification notification)
        {
            NotificationList.Insert(0, notification);
        }
    }
}
