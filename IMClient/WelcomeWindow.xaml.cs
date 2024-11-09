using System.IO;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using Microsoft.Win32;
using Path = System.Windows.Shapes.Path;

namespace IMClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class WelcomeWindow: Window
    {
        public  string _avatarPath = String.Empty;
        public WelcomeWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow registerWindow = new LoginWindow();
            registerWindow.Show();
            this.Close();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {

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
        // 获取输入框的值
        string username = UserNameBox.Text;
        string password = PasswordBox.Password;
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
                formData.Add(new StringContent(username), "username");
                formData.Add(new StringContent(password), "password");

                // 如果选择了头像，添加头像文件
                if (!String.IsNullOrEmpty(_avatarPath))
                {
                    var avatarBytes = File.ReadAllBytes(_avatarPath);
                    var avatarContent = new ByteArrayContent(avatarBytes);
                    avatarContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                    formData.Add(avatarContent, "avatar", Path.GetFileName(_avatarPath));
                }

                // 发送请求
                var response = await httpClient.PostAsync("http://localhost:8080/register", formData);
                
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("注册成功！");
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