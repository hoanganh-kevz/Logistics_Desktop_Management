USE [LogisticsDesktopDB];
GO

-- Build accented characters with NCHAR so command-line tools with a non-UTF-8
-- input code page cannot corrupt Vietnamese text before SQL Server receives it.
DECLARE @CustomerAnName NVARCHAR(100) =
    N'Nguy' + NCHAR(7877) + N'n V' + NCHAR(259) + N'n An';
DECLARE @CustomerAnAddress NVARCHAR(255) =
    N'12 L' + NCHAR(234) + N' L' + NCHAR(7907) + N'i, TP. H' + NCHAR(7891) + N' Ch' + NCHAR(237) + N' Minh';
DECLARE @CustomerBinhName NVARCHAR(100) =
    N'Tr' + NCHAR(7847) + N'n Th' + NCHAR(7883) + N' B' + NCHAR(236) + N'nh';
DECLARE @CustomerBinhAddress NVARCHAR(255) =
    N'45 Hai B' + NCHAR(224) + N' Tr' + NCHAR(432) + N'ng, TP. H' + NCHAR(7891) + N' Ch' + NCHAR(237) + N' Minh';
DECLARE @CustomerCuongName NVARCHAR(100) =
    N'L' + NCHAR(234) + N' Ho' + NCHAR(224) + N'ng C' + NCHAR(432) + NCHAR(7901) + N'ng';
DECLARE @CustomerCuongAddress NVARCHAR(255) =
    N'78 Nguy' + NCHAR(7877) + N'n Hu' + NCHAR(7879) + N', TP. H' + NCHAR(7891) + N' Ch' + NCHAR(237) + N' Minh';
DECLARE @DeliveryAddressAn NVARCHAR(255) =
    NCHAR(272) + NCHAR(432) + NCHAR(7901) + N'ng V' + NCHAR(245) + N' V' + NCHAR(259) + N'n Ng' + NCHAR(226) + N'n, TP. Th' + NCHAR(7911) + N' D' + NCHAR(272) + NCHAR(7913) + N'c';
DECLARE @DeliveryAddressBinh NVARCHAR(255) =
    N'Qu' + NCHAR(7853) + N'n 12, TP. H' + NCHAR(7891) + N' Ch' + NCHAR(237) + N' Minh';
DECLARE @DeliveryAddressCuong NVARCHAR(255) =
    N'G' + NCHAR(242) + N' V' + NCHAR(7845) + N'p, TP. H' + NCHAR(7891) + N' Ch' + NCHAR(237) + N' Minh';

IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE Email = N'an@example.test')
    INSERT INTO dbo.Customers (CustomerName, Phone, Email, Address)
    VALUES (@CustomerAnName, N'0901234567', N'an@example.test', @CustomerAnAddress);
ELSE
    UPDATE dbo.Customers
    SET CustomerName = @CustomerAnName, Phone = N'0901234567', Address = @CustomerAnAddress
    WHERE Email = N'an@example.test';

IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE Email = N'binh@example.test')
    INSERT INTO dbo.Customers (CustomerName, Phone, Email, Address)
    VALUES (@CustomerBinhName, N'0912345678', N'binh@example.test', @CustomerBinhAddress);
ELSE
    UPDATE dbo.Customers
    SET CustomerName = @CustomerBinhName, Phone = N'0912345678', Address = @CustomerBinhAddress
    WHERE Email = N'binh@example.test';

IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE Email = N'cuong@example.test')
    INSERT INTO dbo.Customers (CustomerName, Phone, Email, Address)
    VALUES (@CustomerCuongName, N'0987654321', N'cuong@example.test', @CustomerCuongAddress);
ELSE
    UPDATE dbo.Customers
    SET CustomerName = @CustomerCuongName, Phone = N'0987654321', Address = @CustomerCuongAddress
    WHERE Email = N'cuong@example.test';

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
        (N'DEMO-0001', @CustomerAn, SYSUTCDATETIME(), @CustomerAnAddress, @DeliveryAddressAn,
         @CustomerAnName, N'0901234567', 12.500, N'Pending');
ELSE IF @CustomerAn IS NOT NULL
    UPDATE dbo.Orders
    SET CustomerID = @CustomerAn, PickupAddress = @CustomerAnAddress, DeliveryAddress = @DeliveryAddressAn,
        RecipientName = @CustomerAnName, RecipientPhone = N'0901234567'
    WHERE OrderCode = N'DEMO-0001';

IF @CustomerBinh IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderCode = N'DEMO-0002')
    INSERT INTO dbo.Orders
        (OrderCode, CustomerID, OrderDate, PickupAddress, DeliveryAddress, RecipientName, RecipientPhone, WeightKg, Status)
    VALUES
        (N'DEMO-0002', @CustomerBinh, SYSUTCDATETIME(), @CustomerBinhAddress, @DeliveryAddressBinh,
         @CustomerBinhName, N'0912345678', 7.250, N'InTransit');
ELSE IF @CustomerBinh IS NOT NULL
    UPDATE dbo.Orders
    SET CustomerID = @CustomerBinh, PickupAddress = @CustomerBinhAddress, DeliveryAddress = @DeliveryAddressBinh,
        RecipientName = @CustomerBinhName, RecipientPhone = N'0912345678'
    WHERE OrderCode = N'DEMO-0002';

IF @CustomerCuong IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderCode = N'DEMO-0003')
    INSERT INTO dbo.Orders
        (OrderCode, CustomerID, OrderDate, PickupAddress, DeliveryAddress, RecipientName, RecipientPhone, WeightKg, Status)
    VALUES
        (N'DEMO-0003', @CustomerCuong, SYSUTCDATETIME(), @CustomerCuongAddress, @DeliveryAddressCuong,
         @CustomerCuongName, N'0987654321', 3.000, N'Delivered');
ELSE IF @CustomerCuong IS NOT NULL
    UPDATE dbo.Orders
    SET CustomerID = @CustomerCuong, PickupAddress = @CustomerCuongAddress, DeliveryAddress = @DeliveryAddressCuong,
        RecipientName = @CustomerCuongName, RecipientPhone = N'0987654321'
    WHERE OrderCode = N'DEMO-0003';
GO
