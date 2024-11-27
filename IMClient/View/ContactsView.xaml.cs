using System.Windows;
using System.Windows.Controls;
using IMClient.ViewModels;
using IMClient.Model.UI;

namespace IMClient.View
{
    /// <summary>
    /// ContactsPage.xaml 的交互逻辑
    /// </summary>
    public partial class ContactsView : UserControl
    {
        public ContactsView()
        {
            InitializeComponent();
        }

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((sender as ListView)?.SelectedItem is FriendViewModel selectedFriend)
            {
                ChatWindowViewModel.Instance.GetContactsViewModel()?.ShowFriendDetailsCommand.Execute(selectedFriend);
            }
        }
    }
}
