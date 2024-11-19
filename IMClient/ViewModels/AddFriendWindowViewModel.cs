using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMClient.ViewModels
{
    public partial class AddFriendWindowViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Friend> friendsList = new();

        public AddFriendWindowViewModel()
        {
            FriendsList.Add(new Friend
            {
                Name = "喻子豪",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                IsFriend = true,
            });
            FriendsList.Add(new Friend
            {
                Name = "喻子豪二号",
                Avatar = "https://im-net.oss-cn-wuhan-lr.aliyuncs.com/avatars/20241116/47c3ec5e-67fb-45d5-a17f-04e120524325.jpg",
                IsFriend = false,
            });
        }
    }
}
