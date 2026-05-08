using ElectronicStoreMS.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ElectronicStoreApp
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            this.WindowState = WindowState.Maximized;
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password.Trim();

            string role = string.Empty;
            if (cmbRole.SelectedItem is ComboBoxItem selectedItem)
                role = selectedItem.Content?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter Username and Password!");
                return;
            }

            if (string.IsNullOrEmpty(role))
            {
                ShowError("Please select a Role!");
                return;
            }

            btnLogin.IsEnabled = false;
            btnLogin.Content = "Verifying...";

            try
            {
                using var db = new ElectronicStoreDbContext();

                var user = await db.Users.FirstOrDefaultAsync(u =>
                    u.Username == username &&
                    u.Role == role &&
                    u.IsActive == true);

                if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    SessionManager.CurrentUser = user;
                    MainWindow main = new MainWindow();
                    main.Show();
                    this.Close();
                }
                else
                {
                    ShowError("Invalid Username, Password or Role!");
                }
            }
            catch (System.Exception ex)
            {
                ShowError("Database Error: " + ex.Message);
            }
            finally
            {
                btnLogin.IsEnabled = true;
                btnLogin.Content = "SIGN IN";
            }
        }

        private void ShowError(string message)
        {
            errorBorder.Visibility = Visibility.Visible;
            txtError.Text = message;
        }
        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
                this.WindowState = WindowState.Normal;
            else
                this.WindowState = WindowState.Maximized;
        }
    }
}





/*Ahmed ne login kiya:

Step 1: Type kiya
        Username: c
        Password: ahmed123
        Role: Cashier

Step 2: Validation
        Kuch khali nahi ✅

Step 3: Button disable
        "Verifying..." dikh raha hai

Step 4: Database khula

Step 5: Dhundha:
        Username = ahmed_cashier ✅
        Role = Cashier ✅
        IsActive = true ✅
        User mila!

Step 6: Password check:
        BCrypt.Verify(
          "ahmed123",      ← Ahmed ne type kiya
          "$2a$11$toD..."  ← Database mein
        ) = true ✅

Step 7: Login!
        SessionManager.CurrentUser = Ahmed
        MainWindow khuli
        LoginWindow band hui

*/