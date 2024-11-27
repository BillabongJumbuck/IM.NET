using System.Windows;
using System.Windows.Controls;
using IMClient.ViewModels;
using IMClient.Model.UI;
using System.Windows.Media;
using System.Windows.Media.Animation;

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

        private void FriendButton_Click(object sender, RoutedEventArgs e)
        {
            // 创建动画：TextBlock 向左滑动到 Margin = "-90,0,0,0"
            ThicknessAnimation animation = new ThicknessAnimation
            {
                From = SlidingTextBlock.Margin,
                To = new Thickness(-90, 0, 0, 0),
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new QuadraticEase() // 使用平滑效果
            };

            SlidingTextBlock.BeginAnimation(TextBlock.MarginProperty, animation);

            // 更新按钮状态
            FriendButton.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#07c160"));
            FriendButton.FontWeight = FontWeights.Bold;

            GroupButton.Foreground = Brushes.Gray;
            GroupButton.FontWeight = FontWeights.Normal;
        }

        private void GroupButton_Click(object sender, RoutedEventArgs e)
        {
            // 创建动画：TextBlock 向右滑动到 Margin = "90,0,0,0"
            ThicknessAnimation animation = new ThicknessAnimation
            {
                From = SlidingTextBlock.Margin,
                To = new Thickness(90, 0, 0, 0),
                Duration = TimeSpan.FromSeconds(0.3),
                EasingFunction = new QuadraticEase() // 使用平滑效果
            };

            SlidingTextBlock.BeginAnimation(TextBlock.MarginProperty, animation);

            // 更新按钮状态
            GroupButton.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#07c160"));
            GroupButton.FontWeight = FontWeights.Bold;

            FriendButton.Foreground = Brushes.Gray;
            FriendButton.FontWeight = FontWeights.Normal;
        }
    }
}
