using Gmwog.Wpf.Services;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace Gmwog.Wpf
{
    public partial class AuthWindow : Window
    {
        private readonly ApiClient _client;

        public AuthWindow(ApiClient client, bool openRegistration = false)
        {
            InitializeComponent();
            _client = client;
            AuthTabs.SelectedIndex = openRegistration ? 1 : 0;
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            LoginErrorText.Text = string.Empty;
            IsEnabled = false;
            try
            {
                await _client.LoginAsync(LoginLoginBox.Text.Trim(), LoginPasswordBox.Password);
                DialogResult = true;
            }
            catch (Exception exception)
            {
                LoginErrorText.Text = exception.Message;
            }
            finally
            {
                IsEnabled = true;
            }
        }

        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            RegisterErrorText.Text = string.Empty;
            if (RegisterPasswordBox.Password != RegisterConfirmPasswordBox.Password)
            {
                RegisterErrorText.Text = "Пароли не совпадают.";
                return;
            }

            IsEnabled = false;
            try
            {
                await _client.RegisterAsync(
                    RegisterLoginBox.Text.Trim(),
                    RegisterPasswordBox.Password,
                    RegisterConfirmPasswordBox.Password);
                DialogResult = true;
            }
            catch (Exception exception)
            {
                RegisterErrorText.Text = exception.Message;
            }
            finally
            {
                IsEnabled = true;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
