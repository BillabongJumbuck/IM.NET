using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Cache.Repositories;
using IMClient.Model.Message;
using IMClient.Model.UI;
using IMClient.Model;
using IMClient.WebSocketService;
using IMClient;
using System.Collections.ObjectModel;

public partial class ChatPageViewModel : ObservableObject
{
    [ObservableProperty]
    private ChatParticipantViewModel? selectedParticipant;  // 可以是好友或群聊

    [ObservableProperty]
    private ObservableCollection<ChatParticipantViewModel> chatParticipants = new();  // 包含好友和群聊

    [ObservableProperty]
    private ObservableCollection<ChatParticipantViewModel> filteredParticipants;

    [ObservableProperty]
    private ObservableCollection<ChatMessage> chatHistory = new ObservableCollection<ChatMessage>();

    [ObservableProperty]
    private string searchContent = "";

    [ObservableProperty]
    private string newMessage = "";

    private readonly ChatHistoryRepository _chatHistoryRepository;
    private readonly ChatRecordRepository _chatRecordRepository;

    private int _currentOffset = 0;
    private const int PageSize = 30;
    private bool _hasMoreMessages = true;

    public ChatPageViewModel()
    {
        _chatHistoryRepository = new ChatHistoryRepository();
        _chatRecordRepository = new ChatRecordRepository();
        WebSocketConnection.OnMessageReceived += OnMessageReceived;
        FilteredParticipants = new ObservableCollection<ChatParticipantViewModel>();
        FilterParticipants(string.Empty);
        LoadChatRecordsFromDatabaseAsync();
    }

    // 更新聊天记录，当选中的聊天对象变化时自动切换聊天记录
    partial void OnSelectedParticipantChanged(ChatParticipantViewModel? value)
    {
        if (value != null)
        {
            UpdateSelectedParticipant(value);
        }
    }

    private async void UpdateSelectedParticipant(ChatParticipantViewModel participant)
    {
        SelectedParticipant = participant;

        _currentOffset = 0;
        _hasMoreMessages = true;

        if (participant is FriendViewModel friend)
        {
            // 处理好友聊天记录
            var messages = await _chatHistoryRepository.GetChatMessagesAsync(User.UserId ?? string.Empty, friend.Id, limit: 30);
            foreach (var message in messages)
            {
                if (message.SenderId == User.UserId)
                {
                    message.IsSentByUser = true;
                }
                else
                {
                    message.IsSentByUser = false;
                }
            }
            ChatHistory = new ObservableCollection<ChatMessage>(messages);
        }
        else if (participant is GroupViewModel group)
        {
            // 处理群聊聊天记录
            var messages = await _chatHistoryRepository.GetGroupChatMessagesAsync(User.UserId ?? string.Empty, group.GroupId, limit: 30);
            ChatHistory = new ObservableCollection<ChatMessage>(messages);
        }

        // 清空未读消息计数
        participant.UnreadCount = 0;

        // 更新偏移量
        _currentOffset += ChatHistory.Count;

        // 检查是否还有更多消息
        _hasMoreMessages = ChatHistory.Count == PageSize;
    }

    [RelayCommand]
    private async Task SendMessage()
    {
        if (string.IsNullOrWhiteSpace(NewMessage) || SelectedParticipant == null)
            return;

        ChatMessage chatMessage;
        string participantId = SelectedParticipant is FriendViewModel ? SelectedParticipant.Id : ((GroupViewModel)SelectedParticipant).GroupId;

        if (SelectedParticipant is FriendViewModel friend)
        {
            chatMessage = new ChatMessage
            {
                SenderId = User.UserId ?? string.Empty,
                SenderName = User.UserName ?? string.Empty,
                SenderAvatar = User.UserAvatar ?? string.Empty,
                Content = NewMessage,
                ChatType = "private",
                ContentType = "text",
                Timestamp = DateTime.UtcNow,
                IsSentByUser = true,
                ReceiverId = participantId
            };
            ChatHistory.Add(chatMessage);

            await _chatHistoryRepository.SaveChatMessageAsync(User.UserId ?? string.Empty, chatMessage);

            friend.LastMessage = NewMessage;
            friend.LastMessageTime = chatMessage.Timestamp.ToLocalTime().ToString("HH:mm");

            await WebSocketConnection.SendMessage(chatMessage);
            await _chatRecordRepository.SaveChatRecordAsync(chatMessage, SelectedParticipant, User.UserId ?? string.Empty);
        }
        else if (SelectedParticipant is GroupViewModel group)
        {
            GroupChatMessage groupMessage = new GroupChatMessage
            {
                SenderId = User.UserId ?? string.Empty,
                SenderName = User.UserName ?? string.Empty,
                SenderAvatar = User.UserAvatar ?? string.Empty,
                Content = NewMessage,
                ChatType = "group",
                ContentType = "text",
                Timestamp = DateTime.UtcNow,
                IsSentByUser = true,
                GroupId = group.GroupId,
                GroupAvatar = group.Avatar ?? string.Empty,
            };
            ChatHistory.Add(groupMessage);

            await _chatHistoryRepository.SaveGroupChatMessageAsync(User.UserId ?? string.Empty, groupMessage);
            group.LastMessage = NewMessage;
            group.LastMessageTime = groupMessage.Timestamp.ToLocalTime().ToString("HH:mm");
            await WebSocketConnection.SendMessage(groupMessage);

            await _chatRecordRepository.SaveChatRecordAsync(groupMessage, SelectedParticipant, User.UserId ?? string.Empty);
        }
        else
        {
            throw new InvalidOperationException("Unknown participant type");
        }
        NewMessage = string.Empty;
    }


    public void FilterParticipants(string keyword)
    {
        FilteredParticipants.Clear();

        var filtered = ChatParticipants
            .Where(participant => string.IsNullOrEmpty(keyword) || participant.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var participant in filtered)
        {
            FilteredParticipants.Add(participant);
        }
    }

    private async void LoadChatRecordsFromDatabaseAsync()
    {
        if (string.IsNullOrEmpty(User.UserId))
            return;

        var chatRecords = await _chatRecordRepository.GetChatRecordsByUserIdAsync(User.UserId);

        ChatParticipants.Clear();
        foreach (var record in chatRecords)
        {
            if (record is FriendViewModel friend)
            {
                ChatParticipants.Add(friend);
            }
            else if (record is GroupViewModel group)
            {
                ChatParticipants.Add(group);
            }
        }

        FilterParticipants(string.Empty);
    }


    private void OnMessageReceived(BaseMessage message)
    {
        App.Current.Dispatcher.BeginInvoke(async () =>
        {
            if (message is ChatMessage chatMessage)
            {
                if (message.SenderId == User.UserId)
                    return;
                // 根据 ChatType 判断是私聊还是群聊
                var isPrivateChat = chatMessage.ChatType == "private";

                string? groupId = null;
                string? groupAvatar = null;
                if (!isPrivateChat && message is GroupChatMessage groupChatMessage)
                {
                    groupId = groupChatMessage.GroupId;
                    groupAvatar= groupChatMessage.GroupAvatar;
                    await _chatHistoryRepository.SaveGroupChatMessageAsync(User.UserId ?? string.Empty, groupChatMessage);
                }

                if (isPrivateChat)
                {
                    chatMessage.IsSentByUser = false;
                    //await _chatHistoryRepository.SaveChatMessageAsync(User.UserId ?? string.Empty, chatMessage);
                }


                // 找到对应的聊天参与者
                var participant = isPrivateChat
                    ? ChatParticipants.FirstOrDefault(p => p is FriendViewModel f && f.Id == chatMessage.SenderId)
                    : ChatParticipants.FirstOrDefault(p => p is GroupViewModel g && g.GroupId == groupId);

                if (participant != null)
                {
                    if(selectedParticipant==participant)
                    {
                        ChatHistory.Add(chatMessage);
                    }

                    // 更新最后一条消息
                    if (participant is FriendViewModel friend)
                    {
                        friend.LastMessage = chatMessage.Content;
                        friend.LastMessageTime = chatMessage.Timestamp.ToLocalTime().ToString("HH:mm");
                        friend.UnreadCount++;
                    }
                    else if (participant is GroupViewModel group)
                    {
                        group.LastMessage = chatMessage.Content;
                        group.LastMessageTime = chatMessage.Timestamp.ToLocalTime().ToString("HH:mm");
                        group.UnreadCount++;
                    }

                    await _chatRecordRepository.SaveChatRecordAsync(chatMessage, participant, User.UserId ?? string.Empty);
                }
                else
                {
                    // 如果找不到对应的聊天参与者，新增参与者
                    if (isPrivateChat)
                    {
                        var friend = new FriendViewModel
                        {
                            Id = chatMessage.SenderId,
                            Name = chatMessage.SenderName,
                            Avatar = chatMessage.SenderAvatar ?? string.Empty,
                            LastMessage = chatMessage.Content,
                            LastMessageTime = chatMessage.Timestamp.ToLocalTime().ToString("HH:mm"),
                            UnreadCount = 1
                        };
                        ChatParticipants.Add(friend);
                        FilteredParticipants.Add(friend);
                    }
                    else
                    {
                        var group = new GroupViewModel
                        {
                            GroupId = groupId,
                            Avatar= groupAvatar,
                            Name = chatMessage.SenderName,
                            LastMessage = chatMessage.Content,
                            LastMessageTime = chatMessage.Timestamp.ToLocalTime().ToString("HH:mm"),
                            UnreadCount = 1
                        };
                        ChatParticipants.Add(group);
                        FilteredParticipants.Add(group);
                    }
                }
            }
        });
    }


}
