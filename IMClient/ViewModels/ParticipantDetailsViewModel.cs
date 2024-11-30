using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Model.UI;
using System.Windows;

namespace IMClient.ViewModels
{
    public partial class ParticipantDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string avatar = string.Empty;

        [ObservableProperty]
        private string participantId = string.Empty;

        [ObservableProperty]
        private bool isGroup = false; // 是否为群聊

        private readonly ChatParticipantViewModel _participant;

        public ParticipantDetailsViewModel(ChatParticipantViewModel participant)
        {
            _participant = participant;
            Name = participant.Name;
            Avatar = participant.Avatar;
            ParticipantId = participant is GroupViewModel group ? group.GroupId : participant.Id;
            IsGroup = participant is GroupViewModel;
        }

        [RelayCommand]
        private void SendMessage()
        {
            // 获取 ChatPage 的单例 ViewModel
            var chatViewModel = ChatWindowViewModel.Instance.GetChatPageViewModel();

            if (chatViewModel == null)
                return;

            // 查找是否已存在该聊天项
            var existingParticipant = chatViewModel.ChatParticipants
                .FirstOrDefault(p => (p is FriendViewModel friend && friend.Id == ParticipantId) ||
                                     (p is GroupViewModel group && group.GroupId == ParticipantId));

            if (existingParticipant == null)
            {
                // 如果不存在，创建新的聊天项
                ChatParticipantViewModel newParticipant;
                if (IsGroup)
                {
                    newParticipant = new GroupViewModel
                    {
                        GroupId = ParticipantId,
                        Name = Name,
                        Avatar = Avatar,
                        LastMessage = string.Empty,
                        LastMessageTime = string.Empty,
                        UnreadCount = 0
                    };
                }
                else
                {
                    newParticipant = new FriendViewModel
                    {
                        Id = ParticipantId,
                        Name = Name,
                        Avatar = Avatar,
                        LastMessage = string.Empty,
                        LastMessageTime = string.Empty,
                        UnreadCount = 0
                    };
                }

                chatViewModel.ChatParticipants.Add(newParticipant);
                chatViewModel.FilterParticipants(string.Empty);
                chatViewModel.SelectedParticipant = newParticipant;
            }
            else
            {
                // 如果存在，直接选中
                chatViewModel.SelectedParticipant = existingParticipant;
            }

            // 导航到聊天页面
            ChatWindowViewModel.Instance.NavigateToChat();
        }

        [RelayCommand]
        private void DeleteParticipant()
        {
            var participantType = IsGroup ? "群聊" : "好友";
            var result = MessageBox.Show(
                $"确定要删除 {participantType} {Name} 吗？",
                $"删除{participantType}",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // TODO: 实现删除好友或群聊的逻辑
                MessageBox.Show($"删除{participantType}功能待实现");
            }
        }
    }
}
