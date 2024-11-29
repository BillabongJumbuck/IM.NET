using CommunityToolkit.Mvvm.ComponentModel;
using IMClient.Model.UI;
using System.Collections.ObjectModel;

namespace IMClient.ViewModels
{
    public partial class ContactsPageGroupsListViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<FriendViewModel> groupsList;

        [ObservableProperty]
        private FriendViewModel? selectedGroup;
        
        public ContactsPageGroupsListViewModel()
        {

        }
    }
}
