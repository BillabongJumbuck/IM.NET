using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.WebSocketService;
using IMClient.Model;
using IMClient;
using System.Windows;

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
        WebSocketConnection.OnMessageReceived += OnMessageReceived;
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
        if (string.IsNullOrWhiteSpace(NewMessage) || SelectedFriend == null)
            return;

        // 创建消息对象
        var message = new ChatMessage
        {
            Sender = "我", // 假设 "我" 是固定的发送者
            Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/default-avatar.png", // 替换为用户的头像 URL
            Content = NewMessage,
            Timestamp = DateTime.Now,
            IsSentByUser = true
        };

        // 将消息添加到选中好友的聊天记录中
        SelectedFriend.ChatHistory.Add(message);

        // 更新好友的最后一条消息和时间
        SelectedFriend.LastMessage = NewMessage;
        SelectedFriend.LastMessageTime = DateTime.Now.ToString("HH:mm");

        // TODO: 将消息发送到服务器
        var webSocketMessage = new Message
        {
            SenderId = User.UserId, 
            SenderName = User.UserName, 
            ReceiverId = "1010132889", 
            Content = NewMessage,
            IsRead = false,
            Type = "text",
            Timestamp = DateTime.UtcNow
        };

        try
        {
            await WebSocketConnection.SendMessage(webSocketMessage);
            Console.WriteLine("Message sent successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to send message: {ex.Message}");
            // 这里可以选择显示错误提示或者将消息标记为发送失败
        }

        // 清空输入框
        NewMessage = "";
    }
    private void OnMessageReceived(Message message)
    {
        App.Current.Dispatcher.Invoke(() =>
        {
            // 判断消息是否发给当前用户（私聊）或所在的群组
            if (message.ReceiverId == User.UserId || IsUserInGroup(message.ReceiverId))
            {
                // 查找对应的好友或群组
                var targetFriend = FriendsList.FirstOrDefault(f => f.Name == message.SenderId || f.Name == message.ReceiverId);

                if (targetFriend != null)
                {
                    // 将消息添加到聊天记录
                    targetFriend.ChatHistory.Add(new ChatMessage
                    {
                        Sender = message.SenderName,
                        Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/default-avatar.png", // 可动态设置
                        Content = message.Content,
                        Timestamp = message.Timestamp,
                        IsSentByUser = false
                    });

                    // 更新好友的最后一条消息和时间
                    targetFriend.LastMessage = message.Content;
                    targetFriend.LastMessageTime = message.Timestamp.ToString("HH:mm");

                    // 如果当前窗口正在显示该好友或群组的聊天记录，更新 UI
                    if (SelectedFriend == targetFriend)
                    {
                        ChatHistory = targetFriend.ChatHistory;
                    }
                }
            }
            else
            {
                Console.WriteLine("Message not for this user or group, ignoring.");
            }
        });
    }
    private bool IsUserInGroup(string groupId)
    {
        // 假设群组的 ReceiverId 是群组 ID
        // 检查 FriendsList 中是否包含该群组
        return FriendsList.Any(f => f.Name == groupId);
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
    private string friendId = string.Empty;

    [ObservableProperty]
    private int unreadCount;

    // 每个好友或群的聊天记录
    [ObservableProperty]
    private ObservableCollection<ChatMessage> chatHistory = new();
}
