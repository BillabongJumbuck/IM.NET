using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.WebSocketService;
using IMClient.Model;
using IMClient.Model.UI;
using IMClient;
using IMClient.Cache.Repositories;
using IMClient.Model.Message;

public partial class ChatPageViewModel : ObservableObject
{
    [ObservableProperty]
    private FriendViewModel? selectedFriend;

    [ObservableProperty]
    private ObservableCollection<ChatMessage> chatHistory = new();

    [ObservableProperty]
    private ObservableCollection<FriendViewModel> friendsList = new();

    [ObservableProperty]
    private ObservableCollection<FriendViewModel> filteredFriends;

    [ObservableProperty]
    private string searchContent = "";

    [ObservableProperty]
    private string newMessage = "";

    private readonly ChatHistoryRepository _chatHistoryRepository;
    // 分页控制
    private int _currentOffset = 0;
    private const int PageSize = 30;
    private bool _hasMoreMessages = true;
    public ChatPageViewModel()
    {
        _chatHistoryRepository = new ChatHistoryRepository();
        WebSocketConnection.OnMessageReceived += OnMessageReceived;
        FilteredFriends = new ObservableCollection<FriendViewModel>();
        //仅测试用
        if (User.UserId== "1010132889")
        {
            FriendsList.Add(new FriendViewModel
            {
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Name = "喻子豪一号",
                FriendId = "6007627942",
                UnreadCount = 2,
            });
        }
        else
        {
            FriendsList.Add(new FriendViewModel
            {
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                Name = "喻子豪二号",
                FriendId = "1010132889",
                UnreadCount = 2,
            });
        }
        // 初始化好友列表
        FriendsList.Add(new FriendViewModel
        {
            Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
            Name = "张三",
            FriendId = "张三的ID",
            LastMessage = "今天天气真不错",
            LastMessageTime = "12:30",
            UnreadCount = 2,
        });
        FriendsList.Add(new FriendViewModel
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
        FilterFriends(string.Empty);
    }

    // 更新聊天记录，当选中的好友变化时自动切换聊天记录
    partial void OnSelectedFriendChanged(FriendViewModel? value)
    {
        if (value != null)
        {
            UpdateSelectedFriend(value);
        }
    }

    [RelayCommand]
    private async Task SendMessage()
    {
        if (string.IsNullOrWhiteSpace(NewMessage) || SelectedFriend == null)
            return;

        var chatMessage = new ChatMessage
        {
            SenderId = User.UserId ?? string.Empty,
            SenderName = User.UserName ?? string.Empty,
            SenderAvatar = User.UserAvatar ?? string.Empty,
            ReceiverId = SelectedFriend.FriendId,
            Content = NewMessage,
            ChatType = "private",
            ContentType = "text",
            Timestamp = DateTime.UtcNow,
            
            IsSentByUser = true
        };

        ChatHistory.Add(chatMessage);

        // 更新好友的最后一条消息和时间
        SelectedFriend.LastMessage = NewMessage;
        SelectedFriend.LastMessageTime = chatMessage.Timestamp.ToLocalTime().ToString("HH:mm");

        try
        {
            await WebSocketConnection.SendMessage(chatMessage);
            await _chatHistoryRepository.SaveChatMessageAsync(User.UserId ?? string.Empty, chatMessage);
            Console.WriteLine("Message sent successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to send message: {ex.Message}");
        }

        NewMessage = string.Empty;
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
            }
        });
    }

    private bool IsUserInGroup(string groupId)
    {
        // 假设群组的 ReceiverId 是群组 ID
        // 检查 FriendsList 中是否包含该群组
        return FriendsList.Any(f => f.Name == groupId);
    }

    private async void UpdateSelectedFriend(FriendViewModel friend)
    {
        if (friend != null)
        {
            SelectedFriend = friend;

            _currentOffset = 0;
            _hasMoreMessages = true;
            // 从数据库加载聊天记录
            var messages = await _chatHistoryRepository.GetChatMessagesAsync(User.UserId ?? string.Empty, friend.FriendId, limit: 30);
            foreach (var message in messages)
            {
                if(message.SenderId == User.UserId)
                {
                    message.IsSentByUser = true;
                }
                else
                {
                    message.IsSentByUser = false;
                }
            }
            ChatHistory = new ObservableCollection<ChatMessage>(messages);

            friend.ChatHistory = ChatHistory;

            // 清空未读消息计数
            friend.UnreadCount = 0;

            // 更新偏移量
            _currentOffset += messages.Count;

            // 检查是否还有更多消息
            _hasMoreMessages = messages.Count == PageSize;
        }
    }


    private async Task LoadMoreMessagesAsync()
    {
        if (SelectedFriend == null || !_hasMoreMessages)
            return;

        var olderMessages = await _chatHistoryRepository.GetChatMessagesAsync(User.UserId ?? string.Empty, SelectedFriend.FriendId, PageSize, _currentOffset);

        // 插入到顶部
        foreach (var message in olderMessages)
        {
            ChatHistory.Insert(0, message);
        }

        // 更新偏移量
        _currentOffset += olderMessages.Count;

        // 检查是否还有更多消息
        _hasMoreMessages = olderMessages.Count == PageSize;
    }

    partial void OnSearchContentChanged(string value)
    {
        // 动态过滤好友
        FilterFriends(value);
    }

    private void FilterFriends(string keyword)
    {
        FilteredFriends.Clear();

        var filtered = FriendsList
            .Where(friend => string.IsNullOrEmpty(keyword) || friend.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var friend in filtered)
        {
            FilteredFriends.Add(friend);
        }
    }
}
