using ElectronicStoreMS.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace ElectronicStoreApp
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public partial class SalesWindow : Window
    {
        private ObservableCollection<CartItem> _cartItems = new();
        private System.Collections.Generic.List<Product> _products = new();

        public SalesWindow()
        {
            InitializeComponent();
            LoadProducts();
            dgCart.ItemsSource = _cartItems;
            txtDateTime.Text = DateTime.Now.ToString("ddd, dd MMM yyyy  hh:mm tt");
            if (SessionManager.CurrentUser != null)
                txtCashierName.Text = SessionManager.CurrentUser.FullName;
        }

        private async void LoadProducts()
        {
            try
            {
                using var db = new ElectronicStoreDbContext();
                _products = await db.Products
                    .Where(p => p.StockQuantity > 0)
                    .OrderBy(p => p.ProductName)
                    .ToListAsync();
                cmbProduct.ItemsSource = _products;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void cmbProduct_SelectionChanged(object sender,
            System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbProduct.SelectedItem is Product p)
            {
                txtSelectedPrice.Text = $"Rs. {p.Price:N0}";
                txtSelectedStock.Text = p.StockQuantity.ToString();
            }
        }

        private void btnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (cmbProduct.SelectedItem is not Product product)
            {
                MessageBox.Show("Please select a product!", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity!", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (qty > product.StockQuantity)
            {
                MessageBox.Show($"Only {product.StockQuantity} units available!",
                    "Stock Alert", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var existing = _cartItems.FirstOrDefault(i => i.ProductId == product.ProductId);
            if (existing != null)
            {
                int newQty = existing.Quantity + qty;
                if (newQty > product.StockQuantity)
                {
                    MessageBox.Show($"Cannot exceed available stock of {product.StockQuantity}!",
                        "Stock Alert", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                _cartItems.Remove(existing);
                _cartItems.Add(new CartItem
                {
                    ProductId = existing.ProductId,
                    ProductName = existing.ProductName,
                    UnitPrice = existing.UnitPrice,
                    Quantity = newQty
                });
            }
            else
            {
                _cartItems.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    Quantity = qty
                });
            }

            UpdateBillSummary();
            txtQuantity.Text = "1";
        }

        private void btnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn &&
                btn.Tag is int productId)
            {
                var item = _cartItems.FirstOrDefault(i => i.ProductId == productId);
                if (item != null)
                {
                    _cartItems.Remove(item);
                    UpdateBillSummary();
                }
            }
        }

        private void UpdateBillSummary()
        {
            decimal total = _cartItems.Sum(i => i.TotalPrice);
            int count = _cartItems.Count;
            txtBillItems.Text = count.ToString();
            txtSubtotal.Text = $"Rs. {total:N0}";
            txtTotal.Text = $"Rs. {total:N0}";
            txtCartCount.Text = $"{count} items";
        }

        private async void btnGenerateBill_Click(object sender, RoutedEventArgs e)
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Cart is empty! Please add products.",
                    "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string customerName = txtCustomerName.Text.Trim();
            if (string.IsNullOrEmpty(customerName))
                customerName = "Walk-in Customer";

            try
            {
                using var db = new ElectronicStoreDbContext();
                using var transaction = await db.Database.BeginTransactionAsync();

                foreach (var item in _cartItems)
                {
                    var product = await db.Products.FindAsync(item.ProductId);
                    if (product == null) continue;

                    if (product.StockQuantity < item.Quantity)
                    {
                        await transaction.RollbackAsync();
                        MessageBox.Show(
                            $"Insufficient stock for {item.ProductName}!",
                            "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    product.StockQuantity -= item.Quantity;

                    db.Sales.Add(new ElectronicStoreMS.Models.Sale
                    {
                        ProductId = item.ProductId,
                        UserId = SessionManager.CurrentUser!.UserId,
                        QuantitySold = item.Quantity,
                        TotalAmount = item.TotalPrice,
                        CustomerName = customerName,
                        SaleDate = DateTime.Now
                    });
                }

                await db.SaveChangesAsync();
                await transaction.CommitAsync();

                // Generate PDF Invoice
                var invoiceItems = _cartItems.Select(i => new InvoiceItem
                {
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList();

                decimal grandTotal = _cartItems.Sum(i => i.TotalPrice);
                string cashierName = SessionManager.CurrentUser?.FullName ?? "Cashier";

                string pdfPath = InvoiceGenerator.GenerateInvoice(
                    customerName, cashierName, invoiceItems, grandTotal);

                MessageBox.Show(
                    $"✅ Bill Generated Successfully!\n\n" +
                    $"Customer: {customerName}\n" +
                    $"Items: {_cartItems.Count}\n" +
                    $"Total: Rs. {grandTotal:N0}\n\n" +
                    $"📄 Invoice saved to Desktop:\n{System.IO.Path.GetFileName(pdfPath)}",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // Open PDF automatically
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = pdfPath,
                    UseShellExecute = true
                });

                _cartItems.Clear();
                UpdateBillSummary();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error: {ex.Message}\n\nInner: {ex.InnerException?.Message}\n\nType: {ex.GetType().Name}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClearCart_Click(object sender, RoutedEventArgs e)
        {
            _cartItems.Clear();
            UpdateBillSummary();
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