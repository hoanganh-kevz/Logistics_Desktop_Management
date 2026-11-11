USE [LogisticsDesktopDB];
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE Email = N'an@example.test')
    INSERT INTO dbo.Customers (CustomerName, Phone, Email, Address)
    VALUES (N'Nguyễn Văn An', N'0901234567', N'an@example.test', N'12 Lê Lợi, TP. Hồ Chí Minh');

IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE Email = N'binh@example.test')
    INSERT INTO dbo.Customers (CustomerName, Phone, Email, Address)
    VALUES (N'Trần Thị Bình', N'0912345678', N'binh@example.test', N'45 Hai Bà Trưng, TP. Hồ Chí Minh');

IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE Email = N'cuong@example.test')
    INSERT INTO dbo.Customers (CustomerName, Phone, Email, Address)
    VALUES (N'Lê Hoàng Cường', N'0987654321', N'cuong@example.test', N'78 Nguyễn Huệ, TP. Hồ Chí Minh');
GO

DECLARE @CustomerAn INT;
DECLARE @CustomerBinh INT;
DECLARE @CustomerCuong INT;
SELECT @CustomerAn = CustomerID FROM dbo.Customers WHERE Email = N'an@example.test';
SELECT @CustomerBinh = CustomerID FROM dbo.Customers WHERE Email = N'binh@example.test';
SELECT @CustomerCuong = CustomerID FROM dbo.Customers WHERE Email = N'cuong@example.test';

IF @CustomerAn IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderCode = N'DEMO-0001')
    INSERT INTO dbo.Orders
        (OrderCode, CustomerID, OrderDate, PickupAddress, DeliveryAddress, RecipientName, RecipientPhone, WeightKg, Status)
    VALUES
        (N'DEMO-0001', @CustomerAn, SYSUTCDATETIME(), N'12 Lê Lợi, TP. Hồ Chí Minh',
         N'Đường Võ Văn Ngân, TP. Thủ Đức', N'Nguyễn Văn An', N'0901234567', 12.500, N'Pending');

IF @CustomerBinh IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderCode = N'DEMO-0002')
    INSERT INTO dbo.Orders
        (OrderCode, CustomerID, OrderDate, PickupAddress, DeliveryAddress, RecipientName, RecipientPhone, WeightKg, Status)
    VALUES
        (N'DEMO-0002', @CustomerBinh, SYSUTCDATETIME(), N'45 Hai Bà Trưng, TP. Hồ Chí Minh',
         N'Quận 12, TP. Hồ Chí Minh', N'Trần Thị Bình', N'0912345678', 7.250, N'InTransit');

IF @CustomerCuong IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderCode = N'DEMO-0003')
    INSERT INTO dbo.Orders
        (OrderCode, CustomerID, OrderDate, PickupAddress, DeliveryAddress, RecipientName, RecipientPhone, WeightKg, Status)
    VALUES
        (N'DEMO-0003', @CustomerCuong, SYSUTCDATETIME(), N'78 Nguyễn Huệ, TP. Hồ Chí Minh',
         N'Gò Vấp, TP. Hồ Chí Minh', N'Lê Hoàng Cường', N'0987654321', 3.000, N'Delivered');
GO
