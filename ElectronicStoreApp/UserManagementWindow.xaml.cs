using ElectronicStoreMS.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ElectronicStoreApp
{
    public partial class UserManagementWindow : Window
    {
        private List<User> _allUsers = new();

        public UserManagementWindow()
        {
            InitializeComponent();
            LoadUsers();
        }

        private async void LoadUsers()
        {
            try
            {
                using var db = new ElectronicStoreDbContext();
                _allUsers = await db.Users
                    .OrderBy(u => u.FullName)
                    .ToListAsync();

                dgUsers.ItemsSource = _allUsers;
                txtUserCount.Text = $"{_allUsers.Count} Users";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender,
            System.Windows.Controls.TextChangedEventArgs e)
        {
            string query = txtSearch.Text.ToLower().Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgUsers.ItemsSource = _allUsers;
                return;
            }

            var filtered = _allUsers.Where(u =>
                u.FullName.ToLower().Contains(query) ||
                u.Username.ToLower().Contains(query) ||
                u.Role.ToLower().Contains(query)).ToList();

            dgUsers.ItemsSource = filtered;
        }

        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new UserFormWindow();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
                LoadUsers();
        }

        private void btnEditUser_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn &&
                btn.Tag is int userId)
            {
                var user = _allUsers.FirstOrDefault(u => u.UserId == userId);
                if (user != null)
                {
                    var dialog = new UserFormWindow(user);
                    dialog.Owner = this;
                    if (dialog.ShowDialog() == true)
                        LoadUsers();
                }
            }
        }

        private async void btnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn &&
                btn.Tag is int userId)
            {
                if (userId == SessionManager.CurrentUser?.UserId)
                {
                    MessageBox.Show("You cannot delete your own account!",
                        "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    "Are you sure you want to delete this user?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using var db = new ElectronicStoreDbContext();
                        var user = await db.Users.FindAsync(userId);
                        if (user != null)
                        {
                            db.Users.Remove(user);
                            await db.SaveChangesAsync();
                            LoadUsers();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting user: " + ex.Message);
                    }
                }
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void TopBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }
    }
}