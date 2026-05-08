using ElectronicStoreMS.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace ElectronicStoreApp
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _refreshTimer;

        public MainWindow()
        {
            InitializeComponent();
            this.WindowState = WindowState.Maximized;
            mainBorder.CornerRadius = new CornerRadius(0);
            LoadUserInfo();
            LoadDashboardStats();
            ApplyRBAC();
            txtDate.Text = DateTime.Now.ToString("dddd, dd MMM yyyy");
            StartAutoRefresh();
        }

        private void StartAutoRefresh()
        {
            _refreshTimer = new DispatcherTimer();
            _refreshTimer.Interval = TimeSpan.FromSeconds(05);
            _refreshTimer.Tick += (s, e) =>
            {
                LoadDashboardStats();
                txtDate.Text = DateTime.Now.ToString("dddd, dd MMM yyyy");
            };
            _refreshTimer.Start();
        }

        private void LoadUserInfo()
        {
            if (SessionManager.CurrentUser != null)
            {
                txtUserName.Text = SessionManager.CurrentUser.FullName;
                txtUserRole.Text = SessionManager.CurrentUser.Role.ToUpper();
            }
        }

        private void ApplyRBAC()
        {
            if (SessionManager.CurrentUser == null) return;

            string role = SessionManager.CurrentUser.Role;

            if (role == "Cashier")
            {
                btnDashboard.Visibility = Visibility.Collapsed;
                btnInventory.Visibility = Visibility.Collapsed;
                btnReports.Visibility = Visibility.Collapsed;
                btnSettings.Visibility = Visibility.Collapsed;
                var sales = new SalesWindow();
                sales.Show();
                this.Hide();
            }
            else if (role == "InventoryManager")
            {
                btnDashboard.Visibility = Visibility.Collapsed;
                btnSales.Visibility = Visibility.Collapsed;
                btnReports.Visibility = Visibility.Collapsed;
                btnSettings.Visibility = Visibility.Collapsed;
                var inv = new InventoryWindow();
                inv.Show();
                this.Hide();
            }
            else if (role == "SuperAdmin")
            {
                btnDashboard.Visibility = Visibility.Visible;
                btnInventory.Visibility = Visibility.Visible;
                btnSales.Visibility = Visibility.Visible;
                btnReports.Visibility = Visibility.Visible;
                btnSettings.Visibility = Visibility.Visible;
            }
        }

        private async void LoadDashboardStats()
        {
            try
            {
                using var db = new ElectronicStoreDbContext();
                var today = DateTime.Today;

                decimal todaySales = await db.Sales
                    .Where(s => s.SaleDate.Date == today)
                    .SumAsync(s => (decimal?)s.TotalAmount) ?? 0;

                int totalProducts = await db.Products.CountAsync();
                int lowStock = await db.Products
                    .CountAsync(p => p.StockQuantity <= 5);
                int billsToday = await db.Sales
                    .CountAsync(s => s.SaleDate.Date == today);

                txtTotalSales.Text = $"Rs. {todaySales:N0}";
                txtTotalProducts.Text = totalProducts.ToString();
                txtLowStock.Text = lowStock.ToString();
                txtBillsToday.Text = billsToday.ToString();

                if (lowStock > 0)
                {
                    var lowStockProducts = await db.Products
                        .Where(p => p.StockQuantity <= 5)
                        .Select(p => p.ProductName)
                        .ToListAsync();

                    string productList = string.Join("\n• ", lowStockProducts);
                    MessageBox.Show(
                        $"WARNING: {lowStock} product(s) are low on stock!\n\n• {productList}\n\nPlease restock immediately.",
                        "Low Stock Alert",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stats Error: " + ex.Message);
            }
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn)
            {
                string tag = btn.Tag?.ToString() ?? "";

                if (tag == "Inventory")
                {
                    var inv = new InventoryWindow();
                    inv.Show();
                }
                else if (tag == "Sales")
                {
                    var sales = new SalesWindow();
                    sales.Show();
                }
                else if (tag == "Reports")
                {
                    if (!SessionManager.IsSuperAdmin)
                    {
                        MessageBox.Show("Access Denied! SuperAdmin only.",
                            "Permission Denied",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var reports = new ReportsWindow();
                    reports.Show();
                }
                else if (tag == "Settings")
                {
                    if (!SessionManager.IsSuperAdmin)
                    {
                        MessageBox.Show("Access Denied! SuperAdmin only.",
                            "Permission Denied",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var users = new UserManagementWindow();
                    users.Show();
                }
            }
        }

        private void QuickAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var inv = new InventoryWindow();
            inv.Show();
        }

        private void QuickNewSale_Click(object sender, RoutedEventArgs e)
        {
            var sales = new SalesWindow();
            sales.Show();
        }

        private void QuickViewReports_Click(object sender, RoutedEventArgs e)
        {
            if (!SessionManager.IsSuperAdmin)
            {
                MessageBox.Show("Access Denied! SuperAdmin only.",
                    "Permission Denied",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var reports = new ReportsWindow();
            reports.Show();
        }

        private void TopBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                this.WindowState = WindowState.Normal;
                mainBorder.CornerRadius = new CornerRadius(16);
            }
            else
            {
                this.WindowState = WindowState.Maximized;
                mainBorder.CornerRadius = new CornerRadius(0);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            _refreshTimer?.Stop();
            Application.Current.Shutdown();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            _refreshTimer?.Stop();
            SessionManager.Logout();
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}

/*
 * Majid ne login kiya — MainWindow khuli:

1. LoadUserInfo():
   Sidebar mein dikhaya:
   "Majid Awan — SUPERADMIN"

2. LoadDashboardStats():
   Database se laya:
   💰 Rs. 130,000
   📦 42 Products
   ⚠️ 0 Low Stock
   🧾 1 Bill Today

3. ApplyRBAC():
   SuperAdmin hai — sab buttons visible!

4. StartAutoRefresh():
   Timer shuru — 30 second mein refresh!

Ahmed ne Cashier login kiya:
   ApplyRBAC():
   Cashier hai — Dashboard hide!
   Seedha SalesWindow khul gai!


"MainWindow.xaml.cs dashboard ka
brain hai — user info dikhata hai,
live stats laata hai, role check karta hai,
navigation handle karta hai aur
30 second mein auto refresh karta hai!"
*/