using ElectronicStoreMS.Models;
using System;
using System.Windows;
using System.Windows.Controls;

namespace ElectronicStoreApp
{
    public partial class UserFormWindow : Window
    {
        private User? _user;
        private bool _isEditing = false;

        public UserFormWindow(User? user = null)
        {
            InitializeComponent();

            if (user != null)
            {
                _isEditing = true;
                _user = user;
                txtTitle.Text = "Edit User";
                txtFullName.Text = user.FullName;
                txtUsername.Text = user.Username;
                cmbRole.Text = user.Role;
                cmbStatus.SelectedIndex = user.IsActive ? 0 : 1;
            }
            else
            {
                _user = new User();
            }
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Password.Trim();
            string role = (cmbRole.SelectedItem as ComboBoxItem)
                          ?.Content?.ToString() ?? string.Empty;
            bool isActive = cmbStatus.SelectedIndex == 0;

            if (string.IsNullOrEmpty(fullName))
            {
                ShowError("Full name is required!");
                return;
            }

            if (string.IsNullOrEmpty(username))
            {
                ShowError("Username is required!");
                return;
            }

            if (!_isEditing && string.IsNullOrEmpty(password))
            {
                ShowError("Password is required!");
                return;
            }

            if (string.IsNullOrEmpty(role))
            {
                ShowError("Please select a role!");
                return;
            }

            _user!.FullName = fullName;
            _user.Username = username;
            _user.Role = role;
            _user.IsActive = isActive;

            //Hashing pasword
            if (!string.IsNullOrEmpty(password))
                _user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);

            btnSave.IsEnabled = false;

            try
            {
                using var db = new ElectronicStoreDbContext();

                if (_isEditing)
                    db.Users.Update(_user);
                else
                    db.Users.Add(_user);

                await db.SaveChangesAsync();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                ShowError("Error saving user: " + ex.Message);
            }
            finally
            {
                btnSave.IsEnabled = true;
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void ShowError(string message)
        {
            errorBorder.Visibility = Visibility.Visible;
            txtError.Text = message;
        }
    }
}