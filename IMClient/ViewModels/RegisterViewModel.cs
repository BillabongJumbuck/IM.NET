using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.Windows.Media.Imaging;
using System.Windows;
using System.Net.Http;
using System.IO;

namespace IMClient.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        [ObservableProperty]
        private string userName = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string avatarPath = string.Empty;

        [ObservableProperty]
        private BitmapImage avatarImage = new BitmapImage(new Uri("https://im-net.oss-cn-wuhan-lr.aliyuncs.com/default.png"));

        [ObservableProperty]
        private string? userNameError;

        [ObservableProperty]
        private string? passwordError;

        [ObservableProperty]
        private bool hasUserNameError;

        [ObservableProperty]
        private bool hasPasswordError;

        [RelayCommand]
        private void SelectAvatar()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All Files (*.*)|*.*",
                RestoreDirectory = true,
                Title = "请选择头像"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                AvatarPath = openFileDialog.FileName;
                AvatarImage = new BitmapImage(new Uri(AvatarPath));
            }
        }

        [RelayCommand]
        private async Task Register()
        {
            ResetErrors();
            
            if (!ValidateInput())
                return;

            try 
            {
                using (var httpClient = new HttpClient())
                using (var formData = new MultipartFormDataContent())
                {
                    formData.Add(new StringContent(UserName ?? string.Empty), "UserName");
                    formData.Add(new StringContent(Password ?? string.Empty), "Password");

                    if (!string.IsNullOrEmpty(AvatarPath))
                    {
                        var avatarBytes = File.ReadAllBytes(AvatarPath);
                        var avatarContent = new ByteArrayContent(avatarBytes);
                        avatarContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                        formData.Add(avatarContent, "Avatar", Path.GetFileName(AvatarPath));
                    }

                    var response = await httpClient.PostAsync("http://localhost:8080/user/auth/register", formData);
                    
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        MessageBox.Show(json);
                        // TODO注册成功后的导航逻辑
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

        private bool ValidateInput()
        {
            bool isValid = true;

            if (string.IsNullOrEmpty(UserName))
            {
                UserNameError = "用户名不能为空";
                HasUserNameError = true;
                isValid = false;
            }

            if (string.IsNullOrEmpty(Password))
            {
                PasswordError = "密码不能为空";
                HasPasswordError = true;
                isValid = false;
            }
            else if (Password.Length < 6 || Password.Length > 20)
            {
                PasswordError = "密码长度必须在6-20个字符之间";
                HasPasswordError = true;
                isValid = false;
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(Password, @"^[a-zA-Z0-9_]+$"))
            {
                PasswordError = "密码只能包含字母、数字和下划线";
                HasPasswordError = true;
                isValid = false;
            }

            return isValid;
        }

        private void ResetErrors()
        {
            HasUserNameError = false;
            HasPasswordError = false;
            UserNameError = string.Empty;
            PasswordError = string.Empty;
        }
    }
} 