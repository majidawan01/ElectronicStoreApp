using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicStoreMS.Models
{
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]


        public virtual Product Product { get; set; } = null!;

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [Required]
        public int QuantitySold { get; set; }

        [Required]
        // Price x Quantity = TotalAmount
        // 280,000 x 2 = 560,000
        public decimal TotalAmount { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now;

        public string CustomerName { get; set; } = string.Empty;
    }
}


/*
 Bilal Ahmed ne 1 iPhone 15 Pro kharida:

SaleId       = 15          ← Automatic receipt no
ProductId    = 4           ← iPhone 15 Pro ki ID
Product      = iPhone data ← EF Core ne khud laya
UserId       = 3           ← Ahmed Ali ki ID
User         = Ahmed data  ← EF Core ne khud laya
QuantitySold = 1           ← 1 piece
TotalAmount  = 280,000     ← Price x Qty
SaleDate     = 02/05/2026  ← Automatic
CustomerName = Bilal Ahmed ← Counter par bataya
 */