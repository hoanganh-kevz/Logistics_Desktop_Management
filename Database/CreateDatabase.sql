IF DB_ID(N'LogisticsDesktopDB') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [LogisticsDesktopDB]');
END;
GO

USE [LogisticsDesktopDB];
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        CustomerID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
        CustomerName NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(20) NOT NULL,
        Email NVARCHAR(254) NULL,
        Address NVARCHAR(255) NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        OrderID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
        OrderCode NVARCHAR(50) NULL,
        CustomerID INT NOT NULL,
        OrderDate DATETIME2 NULL CONSTRAINT DF_Orders_OrderDate DEFAULT SYSUTCDATETIME(),
        PickupAddress NVARCHAR(255) NULL,
        DeliveryAddress NVARCHAR(255) NULL,
        RecipientName NVARCHAR(100) NULL,
        RecipientPhone NVARCHAR(20) NULL,
        WeightKg DECIMAL(12,3) NULL,
        Status NVARCHAR(50) NULL,
        TotalAmount DECIMAL(18,2) NULL,
        CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerID)
            REFERENCES dbo.Customers(CustomerID)
    );
END;
GO

-- Add fields required by the demo if the earlier scaffold schema already exists.
IF COL_LENGTH(N'dbo.Orders', N'OrderCode') IS NULL
    ALTER TABLE dbo.Orders ADD OrderCode NVARCHAR(50) NULL;
IF COL_LENGTH(N'dbo.Orders', N'PickupAddress') IS NULL
    ALTER TABLE dbo.Orders ADD PickupAddress NVARCHAR(255) NULL;
IF COL_LENGTH(N'dbo.Orders', N'DeliveryAddress') IS NULL
    ALTER TABLE dbo.Orders ADD DeliveryAddress NVARCHAR(255) NULL;
IF COL_LENGTH(N'dbo.Orders', N'RecipientName') IS NULL
    ALTER TABLE dbo.Orders ADD RecipientName NVARCHAR(100) NULL;
IF COL_LENGTH(N'dbo.Orders', N'RecipientPhone') IS NULL
    ALTER TABLE dbo.Orders ADD RecipientPhone NVARCHAR(20) NULL;
IF COL_LENGTH(N'dbo.Orders', N'WeightKg') IS NULL
    ALTER TABLE dbo.Orders ADD WeightKg DECIMAL(12,3) NULL;
GO

UPDATE customer
SET Phone = COALESCE(NULLIF(Phone, N''), N'00000000'),
    Address = COALESCE(NULLIF(Address, N''), N'Ch' + NCHAR(432) + N'a c' + NCHAR(7853) + N'p nh' + NCHAR(7853) + N't')
FROM dbo.Customers AS customer
WHERE Phone IS NULL OR Phone = N'' OR Address IS NULL OR Address = N'';

UPDATE orders
SET OrderCode = COALESCE(NULLIF(orders.OrderCode, N''),
        N'ORD-' + RIGHT(REPLICATE(N'0', 10) + CONVERT(NVARCHAR(20), orders.OrderID), 10)),
    OrderDate = COALESCE(orders.OrderDate, SYSUTCDATETIME()),
    PickupAddress = COALESCE(NULLIF(orders.PickupAddress, N''), NULLIF(customer.Address, N''), N'Ch' + NCHAR(432) + N'a c' + NCHAR(7853) + N'p nh' + NCHAR(7853) + N't'),
    DeliveryAddress = COALESCE(NULLIF(orders.DeliveryAddress, N''), N'Ch' + NCHAR(432) + N'a c' + NCHAR(7853) + N'p nh' + NCHAR(7853) + N't'),
    RecipientName = COALESCE(NULLIF(orders.RecipientName, N''), customer.CustomerName),
    RecipientPhone = COALESCE(NULLIF(orders.RecipientPhone, N''), NULLIF(customer.Phone, N''), N'00000000'),
    Status = CASE
        WHEN orders.Status IN (N'Pending', N'Confirmed', N'InTransit', N'Delivered', N'Cancelled')
            THEN orders.Status
        WHEN orders.Status = NCHAR(272) + N'ang giao' THEN N'InTransit'
        WHEN orders.Status = NCHAR(272) + NCHAR(227) + N' giao' THEN N'Delivered'
        WHEN orders.Status = NCHAR(272) + NCHAR(227) + N' h' + NCHAR(7911) + N'y' THEN N'Cancelled'
        ELSE N'Pending'
    END
FROM dbo.Orders AS orders
LEFT JOIN dbo.Customers AS customer ON customer.CustomerID = orders.CustomerID;
GO

ALTER TABLE dbo.Customers ALTER COLUMN Phone NVARCHAR(20) NOT NULL;
ALTER TABLE dbo.Customers ALTER COLUMN Address NVARCHAR(255) NOT NULL;
ALTER TABLE dbo.Customers ALTER COLUMN Email NVARCHAR(254) NULL;

ALTER TABLE dbo.Orders ALTER COLUMN OrderCode NVARCHAR(50) NOT NULL;
ALTER TABLE dbo.Orders ALTER COLUMN OrderDate DATETIME2 NOT NULL;
ALTER TABLE dbo.Orders ALTER COLUMN PickupAddress NVARCHAR(255) NOT NULL;
ALTER TABLE dbo.Orders ALTER COLUMN DeliveryAddress NVARCHAR(255) NOT NULL;
ALTER TABLE dbo.Orders ALTER COLUMN RecipientName NVARCHAR(100) NOT NULL;
ALTER TABLE dbo.Orders ALTER COLUMN RecipientPhone NVARCHAR(20) NOT NULL;
ALTER TABLE dbo.Orders ALTER COLUMN Status NVARCHAR(20) NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Orders_OrderCode' AND object_id = OBJECT_ID(N'dbo.Orders'))
    CREATE UNIQUE INDEX UX_Orders_OrderCode ON dbo.Orders(OrderCode);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Orders_CustomerID' AND object_id = OBJECT_ID(N'dbo.Orders'))
    CREATE INDEX IX_Orders_CustomerID ON dbo.Orders(CustomerID);

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Orders_Status' AND parent_object_id = OBJECT_ID(N'dbo.Orders'))
BEGIN
    ALTER TABLE dbo.Orders WITH CHECK ADD CONSTRAINT CK_Orders_Status
        CHECK (Status IN (N'Pending', N'Confirmed', N'InTransit', N'Delivered', N'Cancelled'));
END;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Orders_Customers' AND parent_object_id = OBJECT_ID(N'dbo.Orders'))
BEGIN
    ALTER TABLE dbo.Orders WITH CHECK ADD CONSTRAINT FK_Orders_Customers
        FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(CustomerID);
END;
GO
