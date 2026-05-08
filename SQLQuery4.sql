DELETE FROM [dbo].[Sales];
DELETE FROM [dbo].[Products];

INSERT INTO [dbo].[Products]
(ProductName, Category, Price, StockQuantity, Description, DateAdded)
VALUES
-- Laptops
('Dell Inspiron 15', 'Laptops', 85000, 50, 'Intel Core i5, 8GB RAM, 512GB SSD', GETDATE()),
('HP Pavilion 14', 'Laptops', 95000, 45, 'Intel Core i7, 16GB RAM, 1TB SSD', GETDATE()),
('Lenovo ThinkPad E15', 'Laptops', 110000, 40, 'Intel Core i7, 16GB RAM, 512GB SSD', GETDATE()),
('Acer Aspire 5', 'Laptops', 75000, 35, 'AMD Ryzen 5, 8GB RAM, 256GB SSD', GETDATE()),
('MacBook Air M2', 'Laptops', 250000, 30, 'Apple M2 Chip, 8GB RAM, 256GB SSD', GETDATE()),
('ASUS VivoBook 15', 'Laptops', 70000, 38, 'Intel Core i5, 8GB RAM, 512GB SSD', GETDATE()),

-- Mobile Phones
('Samsung Galaxy S24', 'Mobile Phones', 120000, 60, '6.2 inch, 256GB, 50MP Camera', GETDATE()),
('iPhone 15 Pro', 'Mobile Phones', 280000, 25, 'A17 Pro Chip, 256GB, Titanium', GETDATE()),
('Vivo V30 Pro', 'Mobile Phones', 85000, 45, '6.78 inch, 256GB, 50MP Camera', GETDATE()),
('Oppo Reno 11', 'Mobile Phones', 75000, 50, '6.7 inch, 256GB, 64MP Camera', GETDATE()),
('Xiaomi 14', 'Mobile Phones', 95000, 40, '6.36 inch, 512GB, Leica Camera', GETDATE()),
('Realme GT 5 Pro', 'Mobile Phones', 65000, 55, '6.78 inch, 256GB, 50MP Camera', GETDATE()),

-- Tablets
('iPad Air 5', 'Tablets', 150000, 30, 'M1 Chip, 64GB, 10.9 inch', GETDATE()),
('Samsung Galaxy Tab S9', 'Tablets', 110000, 35, '11 inch, 128GB, Snapdragon 8 Gen 2', GETDATE()),
('Lenovo Tab P12', 'Tablets', 65000, 28, '12.7 inch, 128GB, MediaTek', GETDATE()),
('Huawei MatePad Pro', 'Tablets', 95000, 22, '11 inch, 256GB, HarmonyOS', GETDATE()),
('Microsoft Surface Pro 9', 'Tablets', 280000, 15, '13 inch, 256GB, Intel Core i5', GETDATE()),
('Xiaomi Pad 6', 'Tablets', 55000, 32, '11 inch, 128GB, Snapdragon 870', GETDATE()),

-- Accessories
('Apple AirPods Pro', 'Accessories', 45000, 80, 'Active Noise Cancellation, USB-C', GETDATE()),
('Logitech MX Master 3', 'Accessories', 18000, 65, 'Wireless Mouse, 7 Buttons', GETDATE()),
('Samsung 65W Charger', 'Accessories', 5000, 100, 'Super Fast Charging, USB-C', GETDATE()),
('Anker PowerBank 20000', 'Accessories', 8500, 75, '20000mAh, 65W Fast Charging', GETDATE()),
('Dell 27 Monitor', 'Accessories', 55000, 20, '27 inch, FHD, IPS Panel', GETDATE()),
('Corsair K70 Keyboard', 'Accessories', 22000, 30, 'Mechanical Gaming Keyboard, RGB', GETDATE()),

-- TVs
('Samsung 55 4K Smart TV', 'TVs', 180000, 20, '55 inch, 4K UHD, HDR10+', GETDATE()),
('LG OLED 55 C3', 'TVs', 350000, 12, '55 inch, OLED, Dolby Vision', GETDATE()),
('Sony Bravia X90L', 'TVs', 220000, 15, '55 inch, 4K, Google TV', GETDATE()),
('TCL 65 QLED', 'TVs', 150000, 18, '65 inch, QLED, 4K HDR', GETDATE()),
('Hisense 50 4K TV', 'TVs', 95000, 22, '50 inch, 4K, VIDAA Smart TV', GETDATE()),
('Haier 43 FHD TV', 'TVs', 65000, 30, '43 inch, FHD, Android TV', GETDATE()),

-- Cameras
('Canon EOS R50', 'Cameras', 130000, 20, '24.2MP, 4K Video, WiFi', GETDATE()),
('Sony ZV-E10', 'Cameras', 95000, 18, '24.2MP, 4K, Vlog Camera', GETDATE()),
('Nikon Z30', 'Cameras', 110000, 15, '20.9MP, 4K, Mirrorless', GETDATE()),
('GoPro Hero 12', 'Cameras', 75000, 25, '5.3K Video, HyperSmooth, Waterproof', GETDATE()),
('Fujifilm X-T5', 'Cameras', 280000, 10, '40MP, 6.2K Video, Film Simulation', GETDATE()),
('DJI Osmo Pocket 3', 'Cameras', 85000, 20, '4K, 3 axis Gimbal, 1 inch Sensor', GETDATE()),

-- Audio
('Sony WH-1000XM5', 'Audio', 65000, 40, 'Noise Cancelling Headphones, 30hr', GETDATE()),
('JBL Charge 5', 'Audio', 22000, 55, 'Portable Bluetooth Speaker, IP67', GETDATE()),
('Apple AirPods Max', 'Audio', 95000, 20, 'Over Ear, Active Noise Cancellation', GETDATE()),
('Bose QuietComfort 45', 'Audio', 75000, 25, 'Wireless Headphones, 24hr Battery', GETDATE()),
('Marshall Emberton II', 'Audio', 18000, 45, 'Portable Speaker, IP67, 30hr', GETDATE()),
('Sennheiser HD 560S', 'Audio', 28000, 30, 'Open Back Headphones, Audiophile', GETDATE());