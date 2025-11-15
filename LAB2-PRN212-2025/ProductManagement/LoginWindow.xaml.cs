using System.Windows;
using Services.Implementations;
using Services.Interfaces;

namespace WPFApp
{
    public partial class LoginWindow : Window
    {
        private readonly IAccountService _accountService = new AccountService();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            var username = txtUser.Text.Trim();
            var password = txtPass.Password.Trim();

            var acc = _accountService.Login(username, password);
            if (acc != null)
            {
                var main = new MainWindow();
                main.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password", "Login failed", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
