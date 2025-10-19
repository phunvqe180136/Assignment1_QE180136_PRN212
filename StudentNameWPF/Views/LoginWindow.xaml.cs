using System.Windows;
using StudentNameWPF.ViewModels;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthenticationService _authService;

        public LoginWindow()
        {
            InitializeComponent();
            _authService = new AuthenticationService();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string email = EmailTextBox.Text.Trim();
                string password = PasswordBox.Password;

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    ShowError("Email and password are required.");
                    return;
                }

                // Show loading
                LoginButton.IsEnabled = false;
                LoginButton.Content = "Logging in...";
                LoadingPanel.Visibility = Visibility.Visible;

                var result = _authService.Authenticate(email, password);
                
                if (result.IsSuccess && result.Customer != null)
                {
                    // Store current user
                    Application.Current.Properties["CurrentUser"] = result.Customer;
                    
                    // Navigate to appropriate window
                    if (result.Customer.IsAdmin)
                    {
                        var adminWindow = new AdminMainWindow();
                        adminWindow.Show();
                    }
                    else
                    {
                        var customerWindow = new CustomerMainWindow();
                        customerWindow.Show();
                    }
                    
                    // Close login window
                    this.Close();
                }
                else
                {
                    ShowError(result.Message);
                }
            }
            catch (Exception ex)
            {
                ShowError($"An error occurred: {ex.Message}");
            }
            finally
            {
                // Reset UI
                LoginButton.IsEnabled = true;
                LoginButton.Content = "Login";
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void ShowError(string message)
        {
            ErrorMessageText.Text = message;
            ErrorMessageText.Visibility = string.IsNullOrEmpty(message) ? Visibility.Collapsed : Visibility.Visible;
        }
    }
}
