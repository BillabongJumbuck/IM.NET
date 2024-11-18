using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.View;

namespace IMClient.ViewModels
{
    public partial class ContactsPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Friend> friendsList = new();

        [RelayCommand]
        private void AddFriend()
        {
           AddFriendWindow addFriendWindow = new AddFriendWindow();
           addFriendWindow.ShowDialog();
        }
        public ContactsPageViewModel()
        {
            FriendsList.Add(new Friend
            {
                Name = "喻子豪",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
            });
            FriendsList.Add(new Friend
            {
                Name = "喻子豪二号",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
            });
        }
    }
    // 好友列表项模型
    public class Friend
    {
        public string ? Name { get; set; } 
        public string ? Avatar { get; set; }  

        public bool ? isFriend {  get; set; }
    }
}
