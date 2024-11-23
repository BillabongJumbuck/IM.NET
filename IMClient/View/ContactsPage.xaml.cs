using System.Windows;
using System.Windows.Controls;
using IMClient.ViewModels;
using IMClient.Model.UI;

namespace IMClient.View
{
    /// <summary>
    /// ContactsPage.xaml 的交互逻辑
    /// </summary>
    public partial class ContactsPage : Page
    {
        private static ContactsPageViewModel? _viewModel;

        public ContactsPage()
        {
            InitializeComponent();
            if (_viewModel == null)
            {
                // 获取主窗口的 Frame
                var mainWindow = Application.Current.MainWindow as ChatWindow;
                var mainFrame = mainWindow?.FindName("MainFrame") as Frame;
                
                if (mainFrame != null)
                {
                    var navigationService = new Navigation(mainFrame);
                    _viewModel = new ContactsPageViewModel(navigationService);
                }
            }
            DataContext = _viewModel;
        }

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedFriend = (sender as ListView)?.SelectedItem as FriendViewModel;
            if (selectedFriend != null)
            {
                _viewModel?.ShowFriendDetailsCommand.Execute(selectedFriend);
            }
        }
    }
}
