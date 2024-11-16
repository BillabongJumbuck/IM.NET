using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Model;

namespace IMClient.ViewModels
{
    public partial class ChatWindowViewModel : ObservableObject
    {
        [ObservableProperty]
        private Frame? mainFrame; // Frame 控件，用于页面导航

        [ObservableProperty]
        public string? userAvatarPath;

        [ObservableProperty]
        private ObservableCollection<Message> messages = new();

        [ObservableProperty]
        private ObservableCollection<ChatMessage> chatHistory = new();
        public ChatWindowViewModel()
        {
            userAvatarPath = User.UserAvatar;
            MessageBox.Show(userAvatarPath);

            Messages.Add(new Message
            {
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Name = "喻子豪",
                Content = "你好",
                Time = "21:13"
            });
            Messages.Add(new Message
            {
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Name = "张三",
                Content = "[动画表情]",
                Time = "21:14"
            });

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
        }
    }

    public struct Message
    {
        public string Avatar { get; set; }
        public string Name { get; set; }  
        public string Content { get; set; } 
        public string Time { get; set; } 
    }
    public class ChatMessage
    {
        public string? Sender { get; set; }   
        public string? Avatar { get; set; }   
        public string? Content { get; set; }  
        public DateTime Timestamp { get; set; } 
        public bool IsSentByUser { get; set; }  
    }
}
