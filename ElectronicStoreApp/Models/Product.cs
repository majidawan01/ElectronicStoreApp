using ElectronicStoreMS.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.Windows.Automation;

namespace ElectronicStoreMS.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required, MaxLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; }

        // 👇 YEH NAYA ADD KARO
        public int LowStockThreshold { get; set; } = 5;

        public string Description { get; set; } = string.Empty;

        public DateTime DateAdded { get; set; } = DateTime.Now;
    }
}



/*Jab Majid ne iPhone add kiya:

ProductId = 4          ← Automatic
ProductName = iPhone 15 Pro
Category     = Mobile Phones
Price        = 280,000
StockQuantity = 25        ← 25 pieces godown mein
Description  = A17 Pro Chip, 256GB
DateAdded    = 02/05/2026 ← Automatic

Jab Ahmed ne 1 iPhone becha:
StockQuantity = 25 - 1 = 24 ← Automatic minus!
    */

/*"Product.cs isliye banai taake dukaan ke
har item ka record — naam, price, stock —
database mein store ho sake!"*/