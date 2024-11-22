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
        //仅测试用
        if (User.UserId== "1010132889")
        {
            FriendsList.Add(new FriendItem
            {
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Name = "喻子豪一号",
                FriendId = "6007627942",
                UnreadCount = 2,
            });
        }
        else
        {
            FriendsList.Add(new FriendItem
            {
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Name = "喻子豪二号",
                FriendId = "1010132889",
                UnreadCount = 2,
            });
        }
        // 初始化好友列表
        FriendsList.Add(new FriendItem
        {
            Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
            Name = "张三",
            FriendId = "张三的ID",
            LastMessage = "今天天气真不错",
            LastMessageTime = "12:30",
            UnreadCount = 2,
        });
        FriendsList.Add(new FriendItem
        {
            Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
            Name = "李四的群",
            LastMessage = "[图片]",
            LastMessageTime = "昨天",
            UnreadCount = 0,
            FriendId = "group123",
            ChatHistory = new ObservableCollection<ChatMessage>
            {
                new ChatMessage
                {
                    SenderId = "李四ID",
                    SenderName = "李四",
                    SenderAvatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                    ReceiverId = "group123",
                    Content = "大家好！",
                    ChatType = "group",
                    ContentType = "text",
                    Timestamp = DateTime.Now.AddDays(-1)
                },
                new ChatMessage
                {
                    SenderId = "王五ID",
                    SenderName = "王五",
                    SenderAvatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                    ReceiverId = "group123",
                    Content = "早上好！",
                    ChatType = "group",
                    ContentType = "text",
                    Timestamp = DateTime.Now.AddDays(-1).AddHours(-2)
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

        var chatMessage = new ChatMessage
        {
            SenderId = User.UserId,
            SenderName = User.UserName,
            SenderAvatar = User.UserAvatar,
            ReceiverId = selectedFriend.FriendId,
            Content = NewMessage,
            ChatType = "private", // 或根据实际情况设置为 "group"
            ContentType = "text",
            Timestamp = DateTime.UtcNow,
            IsSentByUser = true
        };
        chatHistory.Add(chatMessage);
        // 添加到聊天历史
        //SelectedFriend.ChatHistory.Add(chatMessage);

        // 更新好友的最后一条消息和时间
        SelectedFriend.LastMessage = NewMessage;
        SelectedFriend.LastMessageTime = chatMessage.Timestamp.ToLocalTime().ToString("HH:mm");

        try
        {
            await WebSocketConnection.SendMessage(chatMessage);
            Console.WriteLine("Message sent successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to send message: {ex.Message}");
        }

        NewMessage = "";
    }

    private void OnMessageReceived(BaseMessage message)
    {
        App.Current.Dispatcher.BeginInvoke(() =>
        {
            if (message is ChatMessage chatMessage)
            {
                Console.WriteLine($"收到消息: ReceiverId={chatMessage.ReceiverId}, SenderId={chatMessage.SenderId}, Content={chatMessage.Content}");
                ChatHistory.Add(new ChatMessage
                {
                    SenderId = chatMessage.SenderId,
                    SenderName = chatMessage.SenderName,
                    SenderAvatar =chatMessage.SenderAvatar,
                    ReceiverId = chatMessage.ReceiverId,
                    Content = chatMessage.Content,
                    ChatType = chatMessage.ChatType,
                    ContentType = chatMessage.ContentType,
                    Timestamp = DateTime.Now.AddMinutes(-30),
                    IsSentByUser= false
                });
                // 判断消息是否发给当前用户（私聊）或所在的群组
                //if (chatMessage.ReceiverId == User.UserId || IsUserInGroup(chatMessage.ReceiverId))
                //{
                //    var targetFriend = chatMessage.ChatType == "private"
                //        ? FriendsList.FirstOrDefault(f => f.FriendId == chatMessage.SenderId) // 私聊消息查找发送者
                //        : FriendsList.FirstOrDefault(f => f.FriendId == chatMessage.ReceiverId); // 群聊消息查找群ID

                //    if (targetFriend != null)
                //    {
                //        Console.WriteLine($"找到目标好友: {targetFriend.Name}");
                //        // 直接添加接收到的消息
                //        targetFriend.ChatHistory.Add(chatMessage);

                //        // 更新好友的最后一条消息和时间
                //        targetFriend.LastMessage = chatMessage.Content;
                //        targetFriend.LastMessageTime = chatMessage.Timestamp.ToLocalTime().ToString("HH:mm");

                //        // 如果不是当前选中的对话，增加未读消息计数
                //        if (SelectedFriend != targetFriend)
                //        {
                //            targetFriend.UnreadCount++;
                //        }

                //        // 如果是当前选中的对话，更新聊天历史
                //        if (SelectedFriend == targetFriend)
                //        {
                //            ChatHistory = targetFriend.ChatHistory;
                //        }
                //    }
                //    else
                //    {
                //        Console.WriteLine("未找到目标好友");
                //    }
                //}
                //else
                //{
                //    Console.WriteLine("消息接收者不是当前用户");
                //}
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
