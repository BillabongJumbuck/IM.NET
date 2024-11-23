using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Model;

namespace IMClient.ViewModels
{
    public partial class ChatWindowViewModel : ObservableObject
    {
        [ObservableProperty]
        public string? userAvatarPath;

        private readonly INavigationService _navigationService;

        public ChatWindowViewModel(Frame frame)
        {
            UserAvatarPath = User.UserAvatar;
            _navigationService = new Navigation(frame);
        }

        [RelayCommand]
        private void NavigateToChat()
        {
            _navigationService.NavigateTo("/View/ChatPage.xaml");
        }

        [RelayCommand]
        private void NavigateToContacts()
        {
            _navigationService.NavigateTo("/View/ContactsPage.xaml");
        }
    }
}
