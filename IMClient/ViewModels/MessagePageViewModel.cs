using CommunityToolkit.Mvvm.ComponentModel;
using IMClient.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace IMClient.ViewModels
{
    public partial class MessagePageViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ChatMessage> chatHistory = new();

        [ObservableProperty]
        private ObservableCollection<FriendItem> friendsList = new();

        public MessagePageViewModel()
        {
            ChatHistory.Add(new ChatMessage
            {
                Sender = "KITE",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Content = "你好",
                Timestamp = DateTime.Now.AddMinutes(-10),
                IsSentByUser = false
            });
            ChatHistory.Add(new ChatMessage
            {
                Sender = "xmtx☆彡",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Content = "啊哈哈哈",
                Timestamp = DateTime.Now.AddMinutes(-9),
                IsSentByUser = false
            });
            ChatHistory.Add(new ChatMessage
            {
                Sender = "xmtx☆彡",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Content = "？",
                Timestamp = DateTime.Now.AddMinutes(-8),
                IsSentByUser = false
            });
            ChatHistory.Add(new ChatMessage
            {
                Sender = "逸意凉润",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Content = "OwO",
                Timestamp = DateTime.Now.AddMinutes(-7),
                IsSentByUser = true
            });

            // 初始化好友列表
            FriendsList.Add(new FriendItem
            {
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Name = "张三",
                LastMessage = "今天天气真不错",
                LastMessageTime = "12:30",
                UnreadCount = 2
            });
            FriendsList.Add(new FriendItem
            {
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Name = "李四的群",
                LastMessage = "[图片]",
                LastMessageTime = "昨天",
                UnreadCount = 0
            });
            // ... 可以继续添加更多好友
        }
    }

    public class ChatMessage
    {
        public string? Sender { get; set; }
        public string? Avatar { get; set; }
        public string? Content { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsSentByUser { get; set; }
    }
    public class FriendItem
    {
        public string Avatar { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string LastMessage { get; set; } = string.Empty;
        public string LastMessageTime { get; set; } = string.Empty;
        public int UnreadCount { get; set; }
    }
}
