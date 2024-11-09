using System.Windows;

namespace IMClient;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void emailTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {

    }

    private void passwordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {

    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {

    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        WelcomeWindow welcomeWindow = new WelcomeWindow();
        welcomeWindow.Show();
        this.Close();
    }
}