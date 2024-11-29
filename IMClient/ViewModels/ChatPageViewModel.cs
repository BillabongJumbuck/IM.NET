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
    private readonly ChatRecordRepository _chatRecordRepository;

    // 分页控制
    private int _currentOffset = 0;
    private const int PageSize = 30;
    private bool _hasMoreMessages = true;
    public ChatPageViewModel()
    {
        _chatHistoryRepository = new ChatHistoryRepository();
        _chatRecordRepository = new ChatRecordRepository();
        WebSocketConnection.OnMessageReceived += OnMessageReceived;
        FilteredFriends = new ObservableCollection<FriendViewModel>();
        FilterFriends(string.Empty);
        LoadChatRecordsFromDatabaseAsync();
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
            await _chatRecordRepository.SaveChatRecordAsync(chatMessage, SelectedFriend, User.UserId);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to send message: {ex.Message}");
        }

        NewMessage = string.Empty;
    }

    private void OnMessageReceived(BaseMessage message)
    {
        App.Current.Dispatcher.BeginInvoke(async () =>
        {
            if (message is ChatMessage chatMessage)
            {
                ChatHistory.Add(chatMessage);

                var friend = FriendsList.FirstOrDefault(f => f.FriendId == chatMessage.SenderId);
                if (friend != null)
                {
                    friend.LastMessage = chatMessage.Content;
                    friend.LastMessageTime = chatMessage.Timestamp.ToLocalTime().ToString("HH:mm");
                    friend.UnreadCount++;
                }
                else
                {
                    friend = new FriendViewModel
                    {
                        FriendId = chatMessage.SenderId,
                        Name = chatMessage.SenderName,
                        Avatar = chatMessage.SenderAvatar!,
                        LastMessage = chatMessage.Content,
                        LastMessageTime = chatMessage.Timestamp.ToLocalTime().ToString("HH:mm"),
                        UnreadCount = 1
                    };
                    FriendsList.Add(friend);
                    FilterFriends(string.Empty);
                    
                }

                await _chatRecordRepository.SaveChatRecordAsync(chatMessage, friend, User.UserId!); // 保存到数据库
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




    partial void OnSearchContentChanged(string value)
    {
        // 动态过滤好友
        FilterFriends(value);
    }

    public void FilterFriends(string keyword)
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

    private async void LoadChatRecordsFromDatabaseAsync()
    {
        if (string.IsNullOrEmpty(User.UserId))
            return;

        var chatRecords = await _chatRecordRepository.GetChatRecordsByUserIdAsync(User.UserId);

        // 清空当前好友列表并重新加载
        FriendsList.Clear();
        foreach (var record in chatRecords)
        {
            FriendsList.Add(record);
        }

        // 应用过滤条件（如果需要）
        FilterFriends(string.Empty);
    }



}
