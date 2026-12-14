IF DB_ID(N'LogisticsDesktopDB') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [LogisticsDesktopDB]');
END;
GO

USE [LogisticsDesktopDB];
GO

-- SQL Server cần các tùy chọn này khi tạo chỉ mục có điều kiện, kể cả chạy qua sqlcmd.
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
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

IF OBJECT_ID(N'dbo.Drivers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Drivers
    (
        DriverID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Drivers PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        PhoneNumber NVARCHAR(20) NOT NULL,
        LicenseNumber NVARCHAR(50) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Drivers_IsActive DEFAULT (1)
    );
END;
GO

-- Tài khoản ứng dụng. Mật khẩu chỉ lưu hash PBKDF2 và salt, không lưu dạng rõ.
IF OBJECT_ID(N'dbo.UserAccounts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserAccounts
    (
        UserID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_UserAccounts PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL,
        DisplayName NVARCHAR(100) NOT NULL,
        PasswordHash VARBINARY(32) NOT NULL,
        PasswordSalt VARBINARY(16) NOT NULL,
        PasswordIterations INT NOT NULL CONSTRAINT DF_UserAccounts_PasswordIterations DEFAULT (310000),
        Role NVARCHAR(30) NOT NULL,
        DriverID INT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_UserAccounts_IsActive DEFAULT (1),
        MustChangePassword BIT NOT NULL CONSTRAINT DF_UserAccounts_MustChangePassword DEFAULT (0),
        FailedLoginCount TINYINT NOT NULL CONSTRAINT DF_UserAccounts_FailedLoginCount DEFAULT (0),
        LockedUntil DATETIME2 NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_UserAccounts_CreatedAt DEFAULT SYSUTCDATETIME(),
        LastLoginAt DATETIME2 NULL,
        CONSTRAINT FK_UserAccounts_Drivers FOREIGN KEY (DriverID)
            REFERENCES dbo.Drivers(DriverID),
        CONSTRAINT CK_UserAccounts_Role CHECK
            (Role IN (N'Administrator', N'Dispatcher', N'Driver', N'WarehouseStaff')),
        CONSTRAINT CK_UserAccounts_DriverRole CHECK
            ((Role = N'Driver' AND DriverID IS NOT NULL) OR (Role <> N'Driver' AND DriverID IS NULL)),
        CONSTRAINT CK_UserAccounts_PasswordIterations CHECK (PasswordIterations BETWEEN 100000 AND 1000000)
    );
END;
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = N'UX_UserAccounts_Username' AND object_id = OBJECT_ID(N'dbo.UserAccounts')
)
    CREATE UNIQUE INDEX UX_UserAccounts_Username ON dbo.UserAccounts(Username);
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = N'UX_UserAccounts_DriverID' AND object_id = OBJECT_ID(N'dbo.UserAccounts')
)
    CREATE UNIQUE INDEX UX_UserAccounts_DriverID ON dbo.UserAccounts(DriverID)
    WHERE DriverID IS NOT NULL;
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        OrderID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
        OrderCode NVARCHAR(50) NULL,
        CustomerID INT NOT NULL,
        DriverID INT NULL,
        OrderDate DATETIME2 NULL CONSTRAINT DF_Orders_OrderDate DEFAULT SYSUTCDATETIME(),
        PickupAddress NVARCHAR(255) NULL,
        DeliveryAddress NVARCHAR(255) NULL,
        RecipientName NVARCHAR(100) NULL,
        RecipientPhone NVARCHAR(20) NULL,
        WeightKg DECIMAL(12,3) NULL,
        ServiceType NVARCHAR(20) NOT NULL CONSTRAINT DF_Orders_ServiceType DEFAULT (N'Standard'),
        Status NVARCHAR(50) NULL,
        ShippingFee DECIMAL(18,2) NOT NULL CONSTRAINT DF_Orders_ShippingFee DEFAULT (0),
        TotalAmount DECIMAL(18,2) NULL,
        CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(CustomerID),
        CONSTRAINT FK_Orders_Drivers FOREIGN KEY (DriverID) REFERENCES dbo.Drivers(DriverID)
    );
END;
GO

IF OBJECT_ID(N'dbo.OrderStatusHistory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderStatusHistory
    (
        HistoryID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderStatusHistory PRIMARY KEY,
        OrderID INT NOT NULL,
        PreviousStatus NVARCHAR(20) NULL,
        NewStatus NVARCHAR(20) NOT NULL,
        ChangedAt DATETIME2 NOT NULL CONSTRAINT DF_OrderStatusHistory_ChangedAt DEFAULT SYSUTCDATETIME(),
        Note NVARCHAR(500) NULL,
        CONSTRAINT FK_OrderStatusHistory_Orders FOREIGN KEY (OrderID)
            REFERENCES dbo.Orders(OrderID)
    );
END;
GO

-- Lưu riêng từng lần thanh toán. MoMoOrderID và RequestID là idempotency keys do ứng dụng tạo.
IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Payments
    (
        PaymentID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Payments PRIMARY KEY,
        OrderID INT NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        PaymentStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Payments_Status DEFAULT (N'Pending'),
        Provider NVARCHAR(30) NOT NULL CONSTRAINT DF_Payments_Provider DEFAULT (N'MoMo'),
        MomoOrderID NVARCHAR(200) NOT NULL,
        RequestID NVARCHAR(50) NOT NULL,
        QrPayload NVARCHAR(MAX) NULL,
        PayUrl NVARCHAR(1000) NULL,
        TransactionID NVARCHAR(50) NULL,
        ResultCode INT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Payments_CreatedAt DEFAULT SYSUTCDATETIME(),
        UpdatedAt DATETIME2 NULL,
        PaidAt DATETIME2 NULL,
        CONSTRAINT FK_Payments_Orders FOREIGN KEY (OrderID)
            REFERENCES dbo.Orders(OrderID) ON DELETE CASCADE,
        CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
        CONSTRAINT CK_Payments_Status CHECK (PaymentStatus IN (N'Pending', N'Paid', N'Failed'))
    );
END;
GO

-- Giao dịch cũ dùng UpdatedAt để lưu thời điểm xác nhận.
IF COL_LENGTH(N'dbo.Payments', N'PaidAt') IS NULL
    ALTER TABLE dbo.Payments ADD PaidAt DATETIME2 NULL;
GO

UPDATE dbo.Payments
SET PaidAt = UpdatedAt
WHERE PaymentStatus = N'Paid' AND PaidAt IS NULL AND UpdatedAt IS NOT NULL;
GO

-- Add fields required by the demo if the earlier scaffold schema already exists.
IF COL_LENGTH(N'dbo.Orders', N'OrderCode') IS NULL
    ALTER TABLE dbo.Orders ADD OrderCode NVARCHAR(50) NULL;
IF COL_LENGTH(N'dbo.Orders', N'DriverID') IS NULL
    ALTER TABLE dbo.Orders ADD DriverID INT NULL;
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
IF COL_LENGTH(N'dbo.Orders', N'ShippingFee') IS NULL
    ALTER TABLE dbo.Orders ADD ShippingFee DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_Orders_ShippingFee DEFAULT (0) WITH VALUES;
IF COL_LENGTH(N'dbo.Orders', N'ServiceType') IS NULL
    ALTER TABLE dbo.Orders ADD ServiceType NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Orders_ServiceType DEFAULT (N'Standard') WITH VALUES;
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

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Drivers_LicenseNumber' AND object_id = OBJECT_ID(N'dbo.Drivers'))
    CREATE UNIQUE INDEX UX_Drivers_LicenseNumber ON dbo.Drivers(LicenseNumber);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Orders_DriverID' AND object_id = OBJECT_ID(N'dbo.Orders'))
    CREATE INDEX IX_Orders_DriverID ON dbo.Orders(DriverID);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_OrderStatusHistory_OrderID_ChangedAt' AND object_id = OBJECT_ID(N'dbo.OrderStatusHistory'))
    CREATE INDEX IX_OrderStatusHistory_OrderID_ChangedAt ON dbo.OrderStatusHistory(OrderID, ChangedAt DESC);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Payments_MomoOrderID' AND object_id = OBJECT_ID(N'dbo.Payments'))
    CREATE UNIQUE INDEX UX_Payments_MomoOrderID ON dbo.Payments(MomoOrderID);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Payments_RequestID' AND object_id = OBJECT_ID(N'dbo.Payments'))
    CREATE UNIQUE INDEX UX_Payments_RequestID ON dbo.Payments(RequestID);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Payments_OrderID_PaymentID' AND object_id = OBJECT_ID(N'dbo.Payments'))
    CREATE INDEX IX_Payments_OrderID_PaymentID ON dbo.Payments(OrderID, PaymentID DESC)
        INCLUDE (PaymentStatus, Amount);

-- Chặn hai yêu cầu thanh toán còn hiệu lực cùng tồn tại trên một đơn.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Payments_OnePendingPerOrder' AND object_id = OBJECT_ID(N'dbo.Payments'))
    CREATE UNIQUE INDEX UX_Payments_OnePendingPerOrder ON dbo.Payments(OrderID)
        WHERE PaymentStatus = N'Pending';

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Payments_PaidAt' AND object_id = OBJECT_ID(N'dbo.Payments'))
    CREATE INDEX IX_Payments_PaidAt ON dbo.Payments(PaidAt, PaymentID)
        INCLUDE (OrderID, Amount, TransactionID) WHERE PaymentStatus = N'Paid';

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

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Orders_Drivers' AND parent_object_id = OBJECT_ID(N'dbo.Orders'))
BEGIN
    ALTER TABLE dbo.Orders WITH CHECK ADD CONSTRAINT FK_Orders_Drivers
        FOREIGN KEY (DriverID) REFERENCES dbo.Drivers(DriverID);
END;

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_OrderStatusHistory_NewStatus' AND parent_object_id = OBJECT_ID(N'dbo.OrderStatusHistory'))
BEGIN
    ALTER TABLE dbo.OrderStatusHistory WITH CHECK ADD CONSTRAINT CK_OrderStatusHistory_NewStatus
        CHECK (NewStatus IN (N'Pending', N'Confirmed', N'InTransit', N'Delivered', N'Cancelled'));
END;

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_OrderStatusHistory_PreviousStatus' AND parent_object_id = OBJECT_ID(N'dbo.OrderStatusHistory'))
BEGIN
    ALTER TABLE dbo.OrderStatusHistory WITH CHECK ADD CONSTRAINT CK_OrderStatusHistory_PreviousStatus
        CHECK (PreviousStatus IS NULL OR PreviousStatus IN (N'Pending', N'Confirmed', N'InTransit', N'Delivered', N'Cancelled'));
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Orders_ServiceType' AND parent_object_id = OBJECT_ID(N'dbo.Orders'))
    ALTER TABLE dbo.Orders WITH CHECK ADD CONSTRAINT CK_Orders_ServiceType
        CHECK (ServiceType IN (N'Standard', N'Express', N'Instant'));
GO

IF OBJECT_ID(N'dbo.Packages', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Packages
    (
        PackageID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Packages PRIMARY KEY,
        OrderID INT NOT NULL,
        Description NVARCHAR(250) NOT NULL,
        ActualWeightKg DECIMAL(12,3) NOT NULL,
        LengthCm DECIMAL(10,2) NOT NULL,
        WidthCm DECIMAL(10,2) NOT NULL,
        HeightCm DECIMAL(10,2) NOT NULL,
        IsFragile BIT NOT NULL CONSTRAINT DF_Packages_IsFragile DEFAULT (0),
        DeclaredValue DECIMAL(18,2) NOT NULL CONSTRAINT DF_Packages_DeclaredValue DEFAULT (0),
        ItemCategory NVARCHAR(100) NOT NULL CONSTRAINT DF_Packages_ItemCategory DEFAULT (N'Hàng hóa'),
        HandlingInstructions NVARCHAR(500) NOT NULL CONSTRAINT DF_Packages_HandlingInstructions DEFAULT (N''),
        Status NVARCHAR(30) NOT NULL CONSTRAINT DF_Packages_Status DEFAULT (N'Created'),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Packages_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Packages_Orders FOREIGN KEY (OrderID)
            REFERENCES dbo.Orders(OrderID) ON DELETE CASCADE,
        CONSTRAINT CK_Packages_Weights CHECK (ActualWeightKg > 0),
        CONSTRAINT CK_Packages_Dimensions CHECK (LengthCm > 0 AND WidthCm > 0 AND HeightCm > 0),
        CONSTRAINT CK_Packages_DeclaredValue CHECK (DeclaredValue >= 0),
        CONSTRAINT CK_Packages_Status CHECK
            (Status IN (N'Created', N'WaitingPickup', N'PickedUp', N'InWarehouse', N'Sorting',
                        N'OutForDelivery', N'InTransit', N'Delivered', N'DeliveryFailed',
                        N'Returning', N'Returned', N'Lost', N'Damaged'))
    );
END;
GO

IF OBJECT_ID(N'dbo.OrderDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderDetails
    (
        OrderDetailID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderDetails PRIMARY KEY,
        OrderID INT NOT NULL,
        ProductName NVARCHAR(150) NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        CONSTRAINT FK_OrderDetails_Orders FOREIGN KEY (OrderID)
            REFERENCES dbo.Orders(OrderID) ON DELETE CASCADE,
        CONSTRAINT CK_OrderDetails_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_OrderDetails_UnitPrice CHECK (UnitPrice >= 0)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Packages_OrderID' AND object_id = OBJECT_ID(N'dbo.Packages'))
    CREATE INDEX IX_Packages_OrderID ON dbo.Packages(OrderID, PackageID);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_OrderDetails_OrderID' AND object_id = OBJECT_ID(N'dbo.OrderDetails'))
    CREATE INDEX IX_OrderDetails_OrderID ON dbo.OrderDetails(OrderID, OrderDetailID);
GO
