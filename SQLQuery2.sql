DELETE FROM [dbo].[Users];

INSERT INTO [dbo].[Users] (Username, PasswordHash, Role, FullName, IsActive)
VALUES 
('majidawan', 'admin123', 'SuperAdmin', 'Majid Awan', 1),
('cashier1', 'cash123', 'Cashier', 'Ahmed Ali', 1),
('stockmanager', 'stock123', 'InventoryManager', 'Sara Khan', 1);