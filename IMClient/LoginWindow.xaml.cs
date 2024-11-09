using System.Net.Http;
using System.Windows;

namespace IMClient;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        // 获取用户ID和密码
        string UserId = LoginUserIDBox.Text;
        string Password = LoginPasswordBox.Password;
        
        // 向localhost:8080/register/login 发送请求 POST方法，并且携带用户名和密码在请求体，JSON格式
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
        }catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        RegisterWindow welcomeWindow = new RegisterWindow();
        welcomeWindow.Show();
        this.Close();
    }
}