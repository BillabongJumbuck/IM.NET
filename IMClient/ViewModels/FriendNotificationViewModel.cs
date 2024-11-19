using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace IMClient.ViewModels
{
    public partial class FriendNotificationViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<FriendNotification> notifications = new();

        public FriendNotificationViewModel()
        {
            // 示例数据
            Notifications.Add(new FriendNotification
            {
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Name = "喻子豪",
                RequestMessage = "请求添加好友"
            });
            Notifications.Add(new FriendNotification
            {
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Name = "喻子豪二号",
                RequestMessage = "希望与您成为好友"
            });
        }

        [RelayCommand]
        private void AcceptRequest(FriendNotification notification)
        {
            // 处理接受好友请求的逻辑
            Notifications.Remove(notification); // 示例：移除该通知
            MessageBox.Show($"{notification.Name} 的好友请求已接受！");
        }

        [RelayCommand]
        private void RejectRequest(FriendNotification notification)
        {
            // 处理拒绝好友请求的逻辑
            Notifications.Remove(notification); // 示例：移除该通知
            MessageBox.Show($"{notification.Name} 的好友请求已拒绝！");
        }
    }
    public class FriendNotification
    {
        public string Avatar { get; set; } // 头像 URL
        public string Name { get; set; }   // 用户名
        public string RequestMessage { get; set; } // 申请信息
    }

}
