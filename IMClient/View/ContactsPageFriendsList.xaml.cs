using IMClient.Model.UI;
using IMClient.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IMClient.View
{
    /// <summary>
    /// ContactsPageFriendsList.xaml 的交互逻辑
    /// </summary>
    public partial class ContactsPageFriendsList : UserControl
    {
        public ContactsPageFriendsList()
        {
            InitializeComponent();
        }
        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // 获取当前选中的好友
            if (DataContext is ContactsPageFriendsListViewModel viewModel && sender is ListView listView)
            {
                var selectedFriend = listView.SelectedItem as FriendViewModel;

                // 更新 ViewModel 的 SelectedFriend 属性
                viewModel.SelectedFriend = selectedFriend;

                // 触发显示好友详情逻辑（如果需要）
                viewModel.ShowFriendDetailsCommand.Execute(null);
            }
        }
    }
}
