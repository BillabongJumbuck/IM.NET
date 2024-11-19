using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Model;

namespace IMClient.ViewModels
{
    public partial class FriendNotificationViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<FriendNotification> notificationList = new();

        public FriendNotificationViewModel()
        {
            // 添加示例数据
            NotificationList.Add(new FriendNotification
            {
                Name = "实验室-张明晨-2023级",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241112/27d100b6-f670-499c-b322-a3bb6d8fb0f6.png",
                Action = "请求加为好友",
                Time = "2024/10/31",
                Message = "留言：我是张明晨2023级",
                Status = "已同意"
            });
            
            NotificationList.Add(new FriendNotification
            {
                Name = "冯彬",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241112/27d100b6-f670-499c-b322-a3bb6d8fb0f6.png",
                Action = "请求加为好友",
                Time = "2024/07/01",
                Message = "留言：我是冯彬",
                Status = "已同意"
            });
        }
    }

    public class FriendNotification
    {
        public string? Name { get; set; }
        public string? Avatar { get; set; }
        public string? Action { get; set; }
        public string? Time { get; set; }
        public string? Message { get; set; }
        public string? Status { get; set; }
    }
}
