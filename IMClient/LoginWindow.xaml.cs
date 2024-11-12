using System.Net.Http;
using System.Windows;
using System.Windows.Media;

namespace IMClient;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        // 重置所有错误提示和边框颜色
        LoginUserIDBox.BorderBrush = new SolidColorBrush(Colors.Gray);
        LoginPasswordBox.BorderBrush = new SolidColorBrush(Colors.Gray);
        UserIdError.Visibility = Visibility.Collapsed;
        PasswordError.Visibility = Visibility.Collapsed;

        bool hasError = false;
        string UserId = LoginUserIDBox.Text;
        string Password = LoginPasswordBox.Password;

        // 检查输入框是否为空
        if (string.IsNullOrEmpty(UserId))
        {
            LoginUserIDBox.BorderBrush = new SolidColorBrush(Colors.Red);
            UserIdError.Text = "(用户ID不能为空)";
            UserIdError.Visibility = Visibility.Visible;
            hasError = true;
        }

        if (string.IsNullOrEmpty(Password))
        {
            LoginPasswordBox.BorderBrush = new SolidColorBrush(Colors.Red);
            PasswordError.Text = "(密码不能为空)";
            PasswordError.Visibility = Visibility.Visible;
            hasError = true;
        }

        if (hasError)
        {
            return;
        }

        // 发送登录请求
        HttpClient client = new HttpClient();
        try
        {
            var content = new StringContent("{\"UserId\":\"" + UserId + "\",\"Password\":\"" + Password + "\"}");
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            var response = client.PostAsync("http://localhost:8080/user/login", content).Result;
            if (response.IsSuccessStatusCode)
            {
                var json = response.Content.ReadAsStringAsync().Result;
                MessageBox.Show(json);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        RegisterWindow registerWindow = new RegisterWindow();
        registerWindow.Show();
        this.Close();
    }
}