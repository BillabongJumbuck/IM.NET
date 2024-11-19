using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;

public partial class ChatPageViewModel : ObservableObject
{
    // 使用 CommunityToolkit 提供的 [ObservableProperty] 简化属性
    [ObservableProperty]
    private ObservableCollection<ChatMessage> chatHistory = new();

    [ObservableProperty]
    private ObservableCollection<FriendItem> friendsList = new();

    // 当前选中的好友或群组
    [ObservableProperty]
    private FriendItem? selectedFriend;

    [ObservableProperty]
    private string searchContent = "";

    [ObservableProperty]
    private string newMessage = "";

    public ChatPageViewModel()
    {
        // 初始化好友列表
        FriendsList.Add(new FriendItem
        {
            Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
            Name = "张三",
            LastMessage = "今天天气真不错",
            LastMessageTime = "12:30",
            UnreadCount = 2,
            ChatHistory = new ObservableCollection<ChatMessage>
            {
                new ChatMessage
                {
                    Sender = "张三",
                    Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                    Content = "今天天气真不错",
                    Timestamp = DateTime.Now.AddMinutes(-30),
                    IsSentByUser = false
                },
                new ChatMessage
                {
                    Sender = "我",
                    Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                    Content = "是啊，阳光真好！",
                    Timestamp = DateTime.Now.AddMinutes(-25),
                    IsSentByUser = true
                }
            }
        });
        FriendsList.Add(new FriendItem
        {
            Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
            Name = "李四的群",
            LastMessage = "[图片]",
            LastMessageTime = "昨天",
            UnreadCount = 0,
            ChatHistory = new ObservableCollection<ChatMessage>
            {
                new ChatMessage
                {
                    Sender = "李四",
                    Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                    Content = "大家好！",
                    Timestamp = DateTime.Now.AddDays(-1),
                    IsSentByUser = false
                },
                new ChatMessage
                {
                    Sender = "王五",
                    Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                    Content = "早上好！",
                    Timestamp = DateTime.Now.AddDays(-1).AddHours(-2),
                    IsSentByUser = false
                }
            }
        });
    }

    // 更新聊天记录，当选中的好友变化时自动切换聊天记录
    partial void OnSelectedFriendChanged(FriendItem? value)
    {
        if (value != null)
        {
            ChatHistory = value.ChatHistory;
        }
    }

    [RelayCommand]
    private async Task SendMessage()
    {
        if (string.IsNullOrWhiteSpace(NewMessage))
            return;

        // TODO: 发送消息的逻辑
        
        // 发送后清空输入框
        NewMessage = "";
    }
}

public partial class ChatMessage : ObservableObject
{
    [ObservableProperty]
    private string? sender;

    [ObservableProperty]
    private string? avatar;

    [ObservableProperty]
    private string? content;

    [ObservableProperty]
    private DateTime timestamp;

    [ObservableProperty]
    private bool isSentByUser;
}

public partial class FriendItem : ObservableObject
{
    [ObservableProperty]
    private string avatar = string.Empty;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string lastMessage = string.Empty;

    [ObservableProperty]
    private string lastMessageTime = string.Empty;

    [ObservableProperty]
    private int unreadCount;

    // 每个好友或群的聊天记录
    [ObservableProperty]
    private ObservableCollection<ChatMessage> chatHistory = new();
}
