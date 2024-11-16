using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;
using System.Text.Json;
using IMClient.Model;
using IMClient.View;

namespace IMClient.ViewModels
{
    public partial class LoginViewModel: ObservableObject
    {
        [ObservableProperty]
        private string loginUserId = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string? userIdError;

        [ObservableProperty]
        private string? passwordError;

        [ObservableProperty]
        private bool hasUserIdError;

        [ObservableProperty]
        private bool hasPasswordError;


        [RelayCommand]
        private async Task Login()
        {
            // 重置所有错误提示和边框颜色
            ResetErrors();

            // 检查输入框是否为空
            if (string.IsNullOrEmpty(LoginUserId))
            {
                HasUserIdError = true;
                UserIdError = "(用户ID不能为空)";
                return;
            }

            if (string.IsNullOrEmpty(Password))
            {
                HasPasswordError = true;
                PasswordError = "(密码不能为空)";
                return;
            }

            // 发送登录请求
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var content = new StringContent("{\"UserId\":\"" + LoginUserId + "\",\"Password\":\"" + Password + "\"}");
                    content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                    var response = await client.PostAsync("http://localhost:8080/user/auth/login", content);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();

                        // 解析 JSON
                        var jsonObject = Newtonsoft.Json.Linq.JObject.Parse(json);

                        string avatar = jsonObject["data"]?["avatar"]?.ToString();

                        if (!string.IsNullOrEmpty(avatar))
                        {
                            User.UserAvatar = avatar; // 将 avatar 字段赋值
                        }

                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            ChatWindow chatWindow = new ChatWindow();
                            chatWindow.Show();

                            // 关闭当前窗口
                            Application.Current.MainWindow?.Close();
                        });

                        MessageBox.Show(json);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void ResetErrors()
        {
            HasUserIdError = false;
            HasPasswordError = false;
            UserIdError = string.Empty;
            PasswordError = string.Empty;
        }
    }
}
