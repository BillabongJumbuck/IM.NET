using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IMClient.Cache.Repositories;
using IMClient.Model.UI;
using IMClient.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace IMClient.ViewModels
{
    public partial class ContactsPageGroupsListViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<FriendViewModel> groupsList;

        [ObservableProperty]
        private FriendViewModel? selectedGroup;
        public ContactsPageGroupsListViewModel(ObservableCollection<FriendViewModel> groupsList)
        {
            GroupsList = groupsList;
        }
    }
}
