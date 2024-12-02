using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Net.Http;
using IMClient.Model.UI;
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
            // WebSocketConnection.OnMessageReceived += OnMessageReceived;
        }
        
        // 将主动请求添加群组通知
        public void JoinGroupRequest(GroupNotification notification)
        {
            NotificationList.Insert(0, notification);
        }
    }
}
