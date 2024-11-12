using System.Windows.Controls;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace IMClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class RegisterWindow: Window
    {
        public  string _avatarPath = String.Empty;
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow registerWindow = new LoginWindow();
            registerWindow.Show();
            this.Close();
        }
        
        private void SelectAvatar(object sender, EventArgs e)
    {
        // 创建 OpenFileDialog 实例
        OpenFileDialog openFileDialog = new OpenFileDialog
        {
            Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All Files (*.*)|*.*",
            RestoreDirectory = true,
            Title = "请选择头像"
        };

        // 显示对话框并检查用户是否选择了文件
        if (openFileDialog.ShowDialog() == true)
        {
            // 获取选中的文件路径
            string selectedFilePath = openFileDialog.FileName;
            _avatarPath = selectedFilePath;

            // 检查文件是否存在
            if (File.Exists(selectedFilePath))
            {
                // 获取按钮模板中的Image控件
                var button = (Button)sender;
                var template = button.Template;
                var avatarImage = template.FindName("AvatarImage", button) as Image;
                
                // 更新图片源
                if (avatarImage != null)
                {
                    avatarImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(selectedFilePath));
                }
            }
        }
    }

    private async void RegisterRequest(object sender, EventArgs e)
    {
        // 重置所有错误提示和边框颜色
        UserNameBox.BorderBrush = new SolidColorBrush(Colors.Gray);
        PasswordBox.BorderBrush = new SolidColorBrush(Colors.Gray);
        UserNameError.Visibility = Visibility.Collapsed;
        PasswordError.Visibility = Visibility.Collapsed;

        bool hasError = false;
        string UserName = UserNameBox.Text;
        string Password = PasswordBox.Password;

        // 检查输入框是否为空
        if (string.IsNullOrEmpty(UserName))
        {
            UserNameBox.BorderBrush = new SolidColorBrush(Colors.Red);
            UserNameError.Text = "(用户名不能为空)";
            UserNameError.Visibility = Visibility.Visible;
            hasError = true;
        }

        if (string.IsNullOrEmpty(Password))
        {
            PasswordBox.BorderBrush = new SolidColorBrush(Colors.Red);
            PasswordError.Text = "(密码不能为空)";
            PasswordError.Visibility = Visibility.Visible;
            hasError = true;
        }
        else if (Password.Length < 6 || Password.Length > 20)
        {
            PasswordBox.BorderBrush = new SolidColorBrush(Colors.Red);
            PasswordError.Text = "(密码长度必须在6-20个字符之间)";
            PasswordError.Visibility = Visibility.Visible;
            hasError = true;
        }
        else if (!System.Text.RegularExpressions.Regex.IsMatch(Password, @"^[a-zA-Z0-9_]+$"))
        {
            PasswordBox.BorderBrush = new SolidColorBrush(Colors.Red);
            PasswordError.Text = "(密码只能包含字母、数字和下划线)";
            PasswordError.Visibility = Visibility.Visible;
            hasError = true;
        }

        if (hasError)
        {
            return;
        }

        // 如果_avatarPath不为空，打开文件流
        if (!String.IsNullOrEmpty(_avatarPath))
        {
            using (FileStream fs = new FileStream(_avatarPath, FileMode.Open, FileAccess.Read))
            {
                // 读取文件内容
                byte[] avatarBytes = new byte[fs.Length];
                fs.Read(avatarBytes, 0, (int)fs.Length);
            }
        }

        try 
        {
            using (var httpClient = new HttpClient())
            using (var formData = new MultipartFormDataContent())
            {
                // 添加用户名和密码
                formData.Add(new StringContent(UserName), "UserName");
                formData.Add(new StringContent(Password), "Password");

                // 如果选择了头像，添加头像文件
                if (!String.IsNullOrEmpty(_avatarPath))
                {
                    var avatarBytes = File.ReadAllBytes(_avatarPath);
                    var avatarContent = new ByteArrayContent(avatarBytes);
                    avatarContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                    formData.Add(avatarContent, "Avatar", Path.GetFileName(_avatarPath));
                }

                // 发送请求
                var response = await httpClient.PostAsync("http://localhost:8080/user/register", formData);
                
                if (response.IsSuccessStatusCode)
                {
                    // MessageBox.Show 显示响应体JSON
                    var json = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(json.ToString());
                    // 可以在这里添加注册成功后的导航逻辑
                }
                else
                {
                    MessageBox.Show($"注册失败：{response.StatusCode}");
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"发生错误：{ex.Message}");
        }
    }
    }
}