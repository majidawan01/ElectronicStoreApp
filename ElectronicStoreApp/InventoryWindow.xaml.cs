using ElectronicStoreMS.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ElectronicStoreApp
{
    public partial class InventoryWindow : Window
    {
        private List<Product> _allProducts = new();

        public InventoryWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        private async void LoadProducts()
        {
            try
            {
                using var db = new ElectronicStoreDbContext();
                _allProducts = await db.Products
                    .OrderBy(p => p.ProductName)
                    .ToListAsync();

                dgProducts.ItemsSource = _allProducts;
                txtProductCount.Text = $"{_allProducts.Count} Products";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string query = txtSearch.Text.ToLower().Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgProducts.ItemsSource = _allProducts;
                return;
            }

            var filtered = _allProducts.Where(p =>
                p.ProductName.ToLower().Contains(query) ||
                (p.Category?.ToLower().Contains(query) ?? false) ||
                p.ProductId.ToString().Contains(query)).ToList();

            dgProducts.ItemsSource = filtered;
        }

        private void btnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ProductFormWindow();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
                LoadProducts();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn &&
                btn.Tag is int productId)
            {
                var product = _allProducts.FirstOrDefault(p => p.ProductId == productId);
                if (product != null)
                {
                    var dialog = new ProductFormWindow(product);
                    dialog.Owner = this;
                    if (dialog.ShowDialog() == true)
                        LoadProducts();
                }
            }
        }

        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn &&
                btn.Tag is int productId)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to delete this product?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using var db = new ElectronicStoreDbContext();
                        var product = await db.Products.FindAsync(productId);
                        if (product != null)
                        {
                            db.Products.Remove(product);
                            await db.SaveChangesAsync();
                            LoadProducts();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting product: " + ex.Message);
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