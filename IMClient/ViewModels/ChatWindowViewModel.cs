using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Model;
using IMClient.View;

namespace IMClient.ViewModels
{
    public partial class ChatWindowViewModel:ObservableObject
    {
        [ObservableProperty]
        public string? userAvatarPath;

        private readonly Frame _mainFrame;

        public ChatWindowViewModel(Frame mainFrame)
        {
            userAvatarPath = User.UserAvatar;
            _mainFrame = mainFrame;
        }

        [RelayCommand]
        private void NavigateToChat()
        {
            _mainFrame.Navigate(new MessagePage());
        }

        [RelayCommand]
        private void NavigateToContacts()
        {
            _mainFrame.Navigate(new ContactsPage());
        }
    }
}
