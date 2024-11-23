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
using IMClient.ViewModels;
using IMClient.Model.UI;

namespace IMClient.View
{
    /// <summary>
    /// ContactsPage.xaml 的交互逻辑
    /// </summary>
    public partial class ContactsPage : Page
    {
        public ContactsPage()
        {
            InitializeComponent();
            DataContext=new ContactsPageViewModel();
        }

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // 获取选中的好友
            var selectedFriend = (sender as ListView)?.SelectedItem as FriendViewModel;
            if (selectedFriend != null)
            {
                // 执行显示好友详情逻辑
                var viewModel = DataContext as ContactsPageViewModel;
                viewModel?.ShowFriendDetailsCommand.Execute(selectedFriend);
            }
        }
    }
}
