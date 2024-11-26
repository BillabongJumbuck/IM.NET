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
using System.Windows.Shapes;
using IMClient.Model.UI;
using IMClient.ViewModels;

namespace IMClient.View
{
    public partial class InitiateGroupChatWindow : Window
    {
        public InitiateGroupChatWindowViewModel ViewModel { get; }
        public InitiateGroupChatWindow()
        {
            InitializeComponent();
            ViewModel = new InitiateGroupChatWindowViewModel();
            DataContext = ViewModel;
        }

        private void OnFriendSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox)
            {
                foreach (var added in e.AddedItems)
                {
                    if (added is FriendViewModel friend)
                    {
                        ViewModel.AddToSelectedFriends(friend);
                    }
                }

                foreach (var removed in e.RemovedItems)
                {
                    if (removed is FriendViewModel friend)
                    {
                        ViewModel.RemoveFromSelectedFriends(friend);
                    }
                }
            }
        }

        private void Grid_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove(); // 拖动窗口
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
