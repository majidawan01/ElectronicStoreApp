using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Colors;
using iText.Layout.Borders;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using System;
using System.Collections.Generic;
using System.IO;

namespace ElectronicStoreApp
{
    public class InvoiceItem
    {
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class InvoiceGenerator
    {
        public static string GenerateInvoice(
            string customerName,
            string cashierName,
            List<InvoiceItem> items,
            decimal grandTotal)
        {
            string fileName = $"Invoice_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            string desktopPath = Environment.GetFolderPath(
                Environment.SpecialFolder.Desktop);
            string filePath = Path.Combine(desktopPath, fileName);

            using var writer = new PdfWriter(filePath);
            using var pdf = new PdfDocument(writer);
            using var document = new Document(pdf);

            document.SetMargins(40, 50, 40, 50);

            // Fonts
            // Fonts
            PdfFont boldFont = PdfFontFactory.CreateFont(
                StandardFonts.HELVETICA_BOLD,
                iText.IO.Font.PdfEncodings.WINANSI,
                PdfFontFactory.EmbeddingStrategy.PREFER_NOT_EMBEDDED);
            PdfFont normalFont = PdfFontFactory.CreateFont(
                StandardFonts.HELVETICA,
                iText.IO.Font.PdfEncodings.WINANSI,
                PdfFontFactory.EmbeddingStrategy.PREFER_NOT_EMBEDDED);

            // Colors
            var darkColor = new DeviceRgb(7, 7, 15);
            var cyanColor = new DeviceRgb(0, 200, 200);
            var whiteColor = new DeviceRgb(255, 255, 255);
            var grayColor = new DeviceRgb(100, 120, 140);
            var lightGray = new DeviceRgb(240, 244, 248);

            // ══════════════════════════
            // STORE HEADER
            // ══════════════════════════
            var headerTable = new Table(1)
                .UseAllAvailableWidth()
                .SetMarginBottom(20);

            var headerCell = new Cell()
                .SetBackgroundColor(darkColor)
                .SetBorder(Border.NO_BORDER)
                .SetPadding(25)
                .SetTextAlignment(TextAlignment.CENTER);

            headerCell.Add(new Paragraph("ELECTRONIC STORE MS")
                .SetFont(boldFont)
                .SetFontSize(22)
                .SetFontColor(cyanColor)
                .SetMarginBottom(4));

            headerCell.Add(new Paragraph("Smart Retail Management System")
                .SetFont(normalFont)
                .SetFontSize(11)
                .SetFontColor(whiteColor)
                .SetMarginBottom(2));

            headerCell.Add(new Paragraph("Developed by: MAJID AWAN")
                .SetFont(normalFont)
                .SetFontSize(10)
                .SetFontColor(grayColor));

            headerTable.AddCell(headerCell);
            document.Add(headerTable);

            // ══════════════════════════
            // INVOICE TITLE
            // ══════════════════════════
            document.Add(new Paragraph("SALES INVOICE")
                .SetFont(boldFont)
                .SetFontSize(18)
                .SetFontColor(darkColor)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(5));

            // Cyan divider
            var dividerTable = new Table(1)
                .UseAllAvailableWidth()
                .SetMarginBottom(20);
            dividerTable.AddCell(new Cell()
                .SetHeight(3)
                .SetBackgroundColor(cyanColor)
                .SetBorder(Border.NO_BORDER));
            document.Add(dividerTable);

            // ══════════════════════════
            // INVOICE INFO
            // ══════════════════════════
            var infoTable = new Table(new float[] { 1, 1 })
                .UseAllAvailableWidth()
                .SetMarginBottom(20);

            var leftCell = new Cell()
                .SetBorder(Border.NO_BORDER)
                .SetPadding(5);

            leftCell.Add(new Paragraph("BILL TO:")
                .SetFont(boldFont)
                .SetFontSize(10)
                .SetFontColor(grayColor));

            leftCell.Add(new Paragraph(customerName)
                .SetFont(boldFont)
                .SetFontSize(14)
                .SetFontColor(darkColor));

            var rightCell = new Cell()
                .SetBorder(Border.NO_BORDER)
                .SetPadding(5)
                .SetTextAlignment(TextAlignment.RIGHT);

            rightCell.Add(new Paragraph($"Invoice Date: {DateTime.Now:dd/MM/yyyy}")
                .SetFont(normalFont)
                .SetFontSize(11)
                .SetFontColor(darkColor));

            rightCell.Add(new Paragraph($"Time: {DateTime.Now:hh:mm tt}")
                .SetFont(normalFont)
                .SetFontSize(11)
                .SetFontColor(darkColor));

            rightCell.Add(new Paragraph($"Cashier: {cashierName}")
                .SetFont(normalFont)
                .SetFontSize(11)
                .SetFontColor(darkColor));

            infoTable.AddCell(leftCell);
            infoTable.AddCell(rightCell);
            document.Add(infoTable);

            // ══════════════════════════
            // ITEMS TABLE
            // ══════════════════════════
            var itemsTable = new Table(new float[] { 3, 1, 2, 2 })
                .UseAllAvailableWidth()
                .SetMarginBottom(20);

            string[] headers = { "Product Name", "Qty", "Unit Price", "Total" };
            foreach (var header in headers)
            {
                itemsTable.AddHeaderCell(new Cell()
                    .SetBackgroundColor(darkColor)
                    .SetBorder(Border.NO_BORDER)
                    .SetPadding(10)
                    .Add(new Paragraph(header)
                        .SetFont(boldFont)
                        .SetFontSize(11)
                        .SetFontColor(cyanColor)));
            }

            bool alternate = false;
            foreach (var item in items)
            {
                var rowBg = alternate ? lightGray : whiteColor;

                itemsTable.AddCell(new Cell()
                    .SetBackgroundColor(rowBg)
                    .SetBorder(Border.NO_BORDER)
                    .SetPadding(10)
                    .Add(new Paragraph(item.ProductName)
                        .SetFont(normalFont)
                        .SetFontSize(11)
                        .SetFontColor(darkColor)));

                itemsTable.AddCell(new Cell()
                    .SetBackgroundColor(rowBg)
                    .SetBorder(Border.NO_BORDER)
                    .SetPadding(10)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .Add(new Paragraph(item.Quantity.ToString())
                        .SetFont(normalFont)
                        .SetFontSize(11)
                        .SetFontColor(darkColor)));

                itemsTable.AddCell(new Cell()
                    .SetBackgroundColor(rowBg)
                    .SetBorder(Border.NO_BORDER)
                    .SetPadding(10)
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .Add(new Paragraph($"Rs. {item.UnitPrice:N0}")
                        .SetFont(normalFont)
                        .SetFontSize(11)
                        .SetFontColor(darkColor)));

                itemsTable.AddCell(new Cell()
                    .SetBackgroundColor(rowBg)
                    .SetBorder(Border.NO_BORDER)
                    .SetPadding(10)
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .Add(new Paragraph($"Rs. {item.TotalPrice:N0}")
                        .SetFont(normalFont)
                        .SetFontSize(11)
                        .SetFontColor(darkColor)));

                alternate = !alternate;
            }

            document.Add(itemsTable);

            // ══════════════════════════
            // TOTAL SECTION
            // ══════════════════════════
            var totalTable = new Table(new float[] { 3, 1 })
                .UseAllAvailableWidth()
                .SetMarginBottom(30);

            totalTable.AddCell(new Cell()
                .SetBorder(Border.NO_BORDER));

            var totalCell = new Cell()
                .SetBackgroundColor(darkColor)
                .SetBorder(Border.NO_BORDER)
                .SetPadding(14)
                .SetTextAlignment(TextAlignment.RIGHT);

            totalCell.Add(new Paragraph("GRAND TOTAL")
                .SetFont(boldFont)
                .SetFontSize(12)
                .SetFontColor(whiteColor));

            totalCell.Add(new Paragraph($"Rs. {grandTotal:N0}")
                .SetFont(boldFont)
                .SetFontSize(20)
                .SetFontColor(cyanColor));

            totalTable.AddCell(totalCell);
            document.Add(totalTable);

            // ══════════════════════════
            // FOOTER
            // ══════════════════════════
            var footerDivider = new Table(1)
                .UseAllAvailableWidth()
                .SetMarginBottom(10);
            footerDivider.AddCell(new Cell()
                .SetHeight(2)
                .SetBackgroundColor(cyanColor)
                .SetBorder(Border.NO_BORDER));
            document.Add(footerDivider);

            document.Add(new Paragraph("Thank you for your purchase!")
                .SetFont(boldFont)
                .SetFontSize(13)
                .SetFontColor(darkColor)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(4));

            document.Add(new Paragraph("Electronic Store MS — Powered by MAJID AWAN")
                .SetFont(normalFont)
                .SetFontSize(9)
                .SetFontColor(grayColor)
                .SetTextAlignment(TextAlignment.CENTER));

            return filePath;
        }
    }
}