
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace StudentProfileApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Enable or disable the Login button
        private void UpdateLoginButton()
        {
            btnLogin.IsEnabled =
                !string.IsNullOrWhiteSpace(txtUsername.Text)
                && !string.IsNullOrWhiteSpace(pwdPassword.Password);
        }

        // Username TextChanged event
        private void txtUsername_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            UpdateLoginButton();
        }

        // Password PasswordChanged event
        private void pwdPassword_PasswordChanged(
            object sender, RoutedEventArgs e)
        {
            UpdateLoginButton();
        }

        // Login button Click event
        private void btnLogin_Click(
            object sender, RoutedEventArgs e)
        {
            if (txtUsername.Text == "student" &&
                pwdPassword.Password == "wpf2026")
            {
                ProfileWindow profile =
                    new ProfileWindow(txtUsername.Text);

                profile.Show();

                Close();
            }
            else
            {
                tbLoginStatus.Text =
                    "Invalid username or password.";

                tbLoginStatus.Foreground = Brushes.Red;

                pwdPassword.Clear();

                pwdPassword.Focus();
            }
        }
    }
}
