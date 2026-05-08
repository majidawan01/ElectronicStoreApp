using ElectronicStoreMS.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ElectronicStoreApp
{
    public partial class ReportsWindow : Window
    {
        private List<Sale> _allSales = new();

        public ReportsWindow()
        {
            InitializeComponent();
            dpFrom.SelectedDate = DateTime.Today;
            dpTo.SelectedDate = DateTime.Today;
            LoadReport(DateTime.Today, DateTime.Today);
        }

        private async void LoadReport(DateTime from, DateTime to)
        {
            try
            {
                using var db = new ElectronicStoreDbContext();

                var sales = await db.Sales
                    .Include(s => s.Product)
                    .Include(s => s.User)
                    .Where(s => s.SaleDate.Date >= from.Date &&
                                s.SaleDate.Date <= to.Date)
                    .OrderByDescending(s => s.SaleDate)
                    .ToListAsync();

                _allSales = sales;
                dgReports.ItemsSource = _allSales;

                decimal totalRevenue = sales.Sum(s => s.TotalAmount);
                int totalTrans = sales.Count;
                decimal avgSale = totalTrans > 0 ? totalRevenue / totalTrans : 0;

                var topProduct = sales
                    .GroupBy(s => s.Product?.ProductName ?? "Unknown")
                    .OrderByDescending(g => g.Sum(s => s.TotalAmount))
                    .FirstOrDefault()?.Key ?? "—";

                txtTotalRevenue.Text = $"Rs. {totalRevenue:N0}";
                txtTotalTransactions.Text = totalTrans.ToString();
                txtAvgSale.Text = $"Rs. {avgSale:N0}";
                txtTopProduct.Text = topProduct;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void txtCustomerSearch_TextChanged(object sender,
            System.Windows.Controls.TextChangedEventArgs e)
        {
            string query = txtCustomerSearch.Text.ToLower().Trim();

            if (string.IsNullOrEmpty(query))
            {
                dgReports.ItemsSource = _allSales;
                return;
            }

            var filtered = _allSales.Where(s =>
                (s.CustomerName?.ToLower().Contains(query) ?? false) ||
                (s.Product?.ProductName?.ToLower().Contains(query) ?? false) ||
                (s.User?.FullName?.ToLower().Contains(query) ?? false))
                .ToList();

            dgReports.ItemsSource = filtered;
        }

        private void btnExportPDF_Click(object sender, RoutedEventArgs e)
        {
            if (_allSales.Count == 0)
            {
                MessageBox.Show("No data to export! Generate a report first.",
                    "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var invoiceItems = _allSales.Select(s => new InvoiceItem
                {
                    ProductName = s.Product?.ProductName ?? "Unknown",
                    Quantity = s.QuantitySold,
                    UnitPrice = s.QuantitySold > 0
                        ? s.TotalAmount / s.QuantitySold : 0
                }).ToList();

                decimal grandTotal = _allSales.Sum(s => s.TotalAmount);
                string cashierName = SessionManager.CurrentUser?.FullName ?? "Admin";
                string dateRange =
                    $"{dpFrom.SelectedDate:dd/MM/yyyy} to {dpTo.SelectedDate:dd/MM/yyyy}";

                string pdfPath = ReportExporter.GenerateReport(
                    dateRange, cashierName, _allSales, grandTotal);

                MessageBox.Show(
                    $"Report exported successfully!\n\n" +
                    $"Saved to Desktop:\n{System.IO.Path.GetFileName(pdfPath)}",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = pdfPath,
                        UseShellExecute = true
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnToday_Click(object sender, RoutedEventArgs e)
        {
            dpFrom.SelectedDate = DateTime.Today;
            dpTo.SelectedDate = DateTime.Today;
            LoadReport(DateTime.Today, DateTime.Today);
        }

        private void btnWeek_Click(object sender, RoutedEventArgs e)
        {
            var from = DateTime.Today.AddDays(-7);
            dpFrom.SelectedDate = from;
            dpTo.SelectedDate = DateTime.Today;
            LoadReport(from, DateTime.Today);
        }

        private void btnMonth_Click(object sender, RoutedEventArgs e)
        {
            var from = new DateTime(DateTime.Today.Year,
                                    DateTime.Today.Month, 1);
            dpFrom.SelectedDate = from;
            dpTo.SelectedDate = DateTime.Today;
            LoadReport(from, DateTime.Today);
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            DateTime from = dpFrom.SelectedDate ?? DateTime.Today;
            DateTime to = dpTo.SelectedDate ?? DateTime.Today;

            if (from > to)
            {
                MessageBox.Show("From date cannot be greater than To date!",
                    "Invalid Range", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            LoadReport(from, to);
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