using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IMClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class WelcomeWindow: Window
    {
        public WelcomeWindow()
        {
            InitializeComponent();
        }

        private void RedirectToRegister(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            // 关闭本窗口，显示注册窗口
            registerWindow.Show();
            Close();
        }
    }
}