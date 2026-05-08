using ElectronicStoreMS.Models;
using System;
using System.Windows;

namespace ElectronicStoreApp
{
    public partial class ProductFormWindow : Window
    {
        private Product? _product;
        private bool _isEditing = false;

        public ProductFormWindow(Product? product = null)
        {
            InitializeComponent();

            if (product != null)
            {
                _isEditing = true;
                _product = product;
                txtTitle.Text = "Edit Product";
                txtProductName.Text = product.ProductName;
                cmbCategory.Text = product.Category;
                txtPrice.Text = product.Price.ToString();
                txtStock.Text = product.StockQuantity.ToString();
                txtDescription.Text = product.Description;
            }
            else
            {
                _product = new Product();
            }
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                ShowError("Product name is required!");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                ShowError("Please enter a valid price!");
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
            {
                ShowError("Please enter a valid stock quantity!");
                return;
            }

            _product.ProductName = txtProductName.Text.Trim();
            _product.Category = cmbCategory.Text.Trim();
            _product.Price = price;
            _product.StockQuantity = stock;
            _product.Description = txtDescription.Text.Trim();

            btnSave.IsEnabled = false;

            try
            {
                using var db = new ElectronicStoreDbContext();

                if (_isEditing)
                    db.Products.Update(_product);
                else
                    db.Products.Add(_product);

                await db.SaveChangesAsync();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                ShowError("Error saving product: " + ex.Message);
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