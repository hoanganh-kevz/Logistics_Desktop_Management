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
        IsActive BIT NOT NULL CONSTRAINT DF_Drivers_IsActive DEFAULT (1),
        BaseSalary DECIMAL(18,2) NOT NULL CONSTRAINT DF_Drivers_BaseSalary DEFAULT (8000000),
        FuelAllowance DECIMAL(18,2) NOT NULL CONSTRAINT DF_Drivers_FuelAllowance DEFAULT (1500000),
        BonusPerDelivery DECIMAL(18,2) NOT NULL CONSTRAINT DF_Drivers_BonusPerDelivery DEFAULT (25000),
        CONSTRAINT CK_Drivers_PayrollAmounts CHECK
            (BaseSalary >= 0 AND FuelAllowance >= 0 AND BonusPerDelivery >= 0)
    );
END;
GO

-- Bổ sung an toàn cho database cũ đã có bảng Drivers.
IF COL_LENGTH(N'dbo.Drivers', N'BaseSalary') IS NULL
    ALTER TABLE dbo.Drivers ADD BaseSalary DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_Drivers_BaseSalary DEFAULT (8000000) WITH VALUES;
IF COL_LENGTH(N'dbo.Drivers', N'FuelAllowance') IS NULL
    ALTER TABLE dbo.Drivers ADD FuelAllowance DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_Drivers_FuelAllowance DEFAULT (1500000) WITH VALUES;
IF COL_LENGTH(N'dbo.Drivers', N'BonusPerDelivery') IS NULL
    ALTER TABLE dbo.Drivers ADD BonusPerDelivery DECIMAL(18,2) NOT NULL
        CONSTRAINT DF_Drivers_BonusPerDelivery DEFAULT (25000) WITH VALUES;
IF NOT EXISTS
(
    SELECT 1 FROM sys.check_constraints
    WHERE name = N'CK_Drivers_PayrollAmounts' AND parent_object_id = OBJECT_ID(N'dbo.Drivers')
)
    ALTER TABLE dbo.Drivers WITH CHECK ADD CONSTRAINT CK_Drivers_PayrollAmounts
        CHECK (BaseSalary >= 0 AND FuelAllowance >= 0 AND BonusPerDelivery >= 0);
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

IF OBJECT_ID(N'dbo.Warehouses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Warehouses
    (
        WarehouseID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Warehouses PRIMARY KEY,
        WarehouseCode NVARCHAR(20) NOT NULL,
        WarehouseName NVARCHAR(100) NOT NULL,
        Address NVARCHAR(255) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Warehouses_IsActive DEFAULT (1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Warehouses_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_Warehouses_WarehouseCode UNIQUE (WarehouseCode)
    );
END;
GO

IF OBJECT_ID(N'dbo.InventoryItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.InventoryItems
    (
        ItemID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_InventoryItems PRIMARY KEY,
        SKU NVARCHAR(50) NOT NULL,
        ItemName NVARCHAR(150) NOT NULL,
        Category NVARCHAR(100) NOT NULL CONSTRAINT DF_InventoryItems_Category DEFAULT (N''),
        Unit NVARCHAR(20) NOT NULL,
        ReorderLevel DECIMAL(18,3) NOT NULL CONSTRAINT DF_InventoryItems_ReorderLevel DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_InventoryItems_IsActive DEFAULT (1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_InventoryItems_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_InventoryItems_SKU UNIQUE (SKU),
        CONSTRAINT CK_InventoryItems_ReorderLevel CHECK (ReorderLevel >= 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.WarehouseInventory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WarehouseInventory
    (
        WarehouseID INT NOT NULL,
        ItemID INT NOT NULL,
        Quantity DECIMAL(18,3) NOT NULL CONSTRAINT DF_WarehouseInventory_Quantity DEFAULT (0),
        UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_WarehouseInventory_UpdatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_WarehouseInventory PRIMARY KEY (WarehouseID, ItemID),
        CONSTRAINT FK_WarehouseInventory_Warehouses FOREIGN KEY (WarehouseID)
            REFERENCES dbo.Warehouses(WarehouseID),
        CONSTRAINT FK_WarehouseInventory_Items FOREIGN KEY (ItemID)
            REFERENCES dbo.InventoryItems(ItemID),
        CONSTRAINT CK_WarehouseInventory_Quantity CHECK (Quantity >= 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.InventoryMovements', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.InventoryMovements
    (
        MovementID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_InventoryMovements PRIMARY KEY,
        ReferenceNumber NVARCHAR(60) NOT NULL,
        WarehouseID INT NOT NULL,
        ItemID INT NOT NULL,
        MovementType NVARCHAR(10) NOT NULL,
        Quantity DECIMAL(18,3) NOT NULL,
        UnitCost DECIMAL(18,2) NOT NULL CONSTRAINT DF_InventoryMovements_UnitCost DEFAULT (0),
        Note NVARCHAR(500) NOT NULL CONSTRAINT DF_InventoryMovements_Note DEFAULT (N''),
        CreatedBy NVARCHAR(100) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_InventoryMovements_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_InventoryMovements_ReferenceNumber UNIQUE (ReferenceNumber),
        CONSTRAINT FK_InventoryMovements_Warehouses FOREIGN KEY (WarehouseID)
            REFERENCES dbo.Warehouses(WarehouseID),
        CONSTRAINT FK_InventoryMovements_Items FOREIGN KEY (ItemID)
            REFERENCES dbo.InventoryItems(ItemID),
        CONSTRAINT CK_InventoryMovements_Type CHECK (MovementType IN (N'Inbound', N'Outbound')),
        CONSTRAINT CK_InventoryMovements_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_InventoryMovements_UnitCost CHECK (UnitCost >= 0)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_WarehouseInventory_ItemID' AND object_id = OBJECT_ID(N'dbo.WarehouseInventory'))
    CREATE INDEX IX_WarehouseInventory_ItemID ON dbo.WarehouseInventory(ItemID, WarehouseID);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_InventoryMovements_Warehouse_Item_CreatedAt' AND object_id = OBJECT_ID(N'dbo.InventoryMovements'))
    CREATE INDEX IX_InventoryMovements_Warehouse_Item_CreatedAt
        ON dbo.InventoryMovements(WarehouseID, ItemID, CreatedAt DESC)
        INCLUDE (MovementType, Quantity, UnitCost, ReferenceNumber);
GO

IF OBJECT_ID(N'dbo.Vehicles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehicles
    (
        VehicleID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vehicles PRIMARY KEY,
        VehicleCode NVARCHAR(20) NOT NULL,
        LicensePlate NVARCHAR(15) NOT NULL,
        VehicleType NVARCHAR(30) NOT NULL,
        MakeModel NVARCHAR(100) NOT NULL CONSTRAINT DF_Vehicles_MakeModel DEFAULT (N''),
        CapacityKg DECIMAL(12,3) NOT NULL,
        OdometerKm DECIMAL(12,2) NOT NULL CONSTRAINT DF_Vehicles_OdometerKm DEFAULT (0),
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Vehicles_Status DEFAULT (N'Available'),
        Notes NVARCHAR(500) NOT NULL CONSTRAINT DF_Vehicles_Notes DEFAULT (N''),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Vehicles_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_Vehicles_VehicleCode UNIQUE (VehicleCode),
        CONSTRAINT UQ_Vehicles_LicensePlate UNIQUE (LicensePlate),
        CONSTRAINT CK_Vehicles_Type CHECK (VehicleType IN (N'Motorcycle', N'Van', N'Truck', N'ContainerTruck', N'Other')),
        CONSTRAINT CK_Vehicles_Capacity CHECK (CapacityKg > 0),
        CONSTRAINT CK_Vehicles_Odometer CHECK (OdometerKm >= 0),
        CONSTRAINT CK_Vehicles_Status CHECK (Status IN (N'Available', N'Maintenance', N'Inactive'))
    );
END;
GO

IF OBJECT_ID(N'dbo.DriverVehicleAssignments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DriverVehicleAssignments
    (
        AssignmentID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DriverVehicleAssignments PRIMARY KEY,
        VehicleID INT NOT NULL,
        DriverID INT NOT NULL,
        AssignedAt DATETIME2 NOT NULL CONSTRAINT DF_DriverVehicleAssignments_AssignedAt DEFAULT SYSUTCDATETIME(),
        AssignedBy NVARCHAR(100) NOT NULL,
        AssignmentNote NVARCHAR(500) NOT NULL CONSTRAINT DF_DriverVehicleAssignments_AssignmentNote DEFAULT (N''),
        ReleasedAt DATETIME2 NULL,
        ReleasedBy NVARCHAR(100) NULL,
        ReleaseNote NVARCHAR(500) NULL,
        CONSTRAINT FK_DriverVehicleAssignments_Vehicles FOREIGN KEY (VehicleID)
            REFERENCES dbo.Vehicles(VehicleID),
        CONSTRAINT FK_DriverVehicleAssignments_Drivers FOREIGN KEY (DriverID)
            REFERENCES dbo.Drivers(DriverID),
        CONSTRAINT CK_DriverVehicleAssignments_Release CHECK
            ((ReleasedAt IS NULL AND ReleasedBy IS NULL) OR (ReleasedAt IS NOT NULL AND ReleasedBy IS NOT NULL))
    );
END;
GO

IF OBJECT_ID(N'dbo.VehicleMaintenances', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VehicleMaintenances
    (
        MaintenanceID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_VehicleMaintenances PRIMARY KEY,
        VehicleID INT NOT NULL,
        MaintenanceType NVARCHAR(20) NOT NULL,
        Description NVARCHAR(250) NOT NULL,
        ServiceDate DATE NOT NULL,
        OdometerKm DECIMAL(12,2) NOT NULL,
        Cost DECIMAL(18,2) NOT NULL CONSTRAINT DF_VehicleMaintenances_Cost DEFAULT (0),
        NextServiceDate DATE NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_VehicleMaintenances_Status DEFAULT (N'Scheduled'),
        RecordedBy NVARCHAR(100) NOT NULL,
        CompletedAt DATETIME2 NULL,
        Note NVARCHAR(500) NOT NULL CONSTRAINT DF_VehicleMaintenances_Note DEFAULT (N''),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_VehicleMaintenances_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_VehicleMaintenances_Vehicles FOREIGN KEY (VehicleID)
            REFERENCES dbo.Vehicles(VehicleID),
        CONSTRAINT CK_VehicleMaintenances_Type CHECK
            (MaintenanceType IN (N'Periodic', N'Repair', N'Inspection', N'Tires', N'Other')),
        CONSTRAINT CK_VehicleMaintenances_Odometer CHECK (OdometerKm >= 0),
        CONSTRAINT CK_VehicleMaintenances_Cost CHECK (Cost >= 0),
        CONSTRAINT CK_VehicleMaintenances_Status CHECK (Status IN (N'Scheduled', N'Completed')),
        CONSTRAINT CK_VehicleMaintenances_Completion CHECK
            ((Status = N'Scheduled' AND CompletedAt IS NULL) OR (Status = N'Completed' AND CompletedAt IS NOT NULL))
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_DriverVehicleAssignments_ActiveVehicle' AND object_id = OBJECT_ID(N'dbo.DriverVehicleAssignments'))
    CREATE UNIQUE INDEX UX_DriverVehicleAssignments_ActiveVehicle
        ON dbo.DriverVehicleAssignments(VehicleID) WHERE ReleasedAt IS NULL;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_DriverVehicleAssignments_ActiveDriver' AND object_id = OBJECT_ID(N'dbo.DriverVehicleAssignments'))
    CREATE UNIQUE INDEX UX_DriverVehicleAssignments_ActiveDriver
        ON dbo.DriverVehicleAssignments(DriverID) WHERE ReleasedAt IS NULL;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DriverVehicleAssignments_History' AND object_id = OBJECT_ID(N'dbo.DriverVehicleAssignments'))
    CREATE INDEX IX_DriverVehicleAssignments_History
        ON dbo.DriverVehicleAssignments(DriverID, AssignedAt DESC)
        INCLUDE (VehicleID, ReleasedAt, AssignedBy);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_VehicleMaintenances_Vehicle_ServiceDate' AND object_id = OBJECT_ID(N'dbo.VehicleMaintenances'))
    CREATE INDEX IX_VehicleMaintenances_Vehicle_ServiceDate
        ON dbo.VehicleMaintenances(VehicleID, ServiceDate DESC)
        INCLUDE (Status, Cost, NextServiceDate);
GO

IF OBJECT_ID(N'dbo.DeliveryRoutes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DeliveryRoutes
    (
        RouteID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DeliveryRoutes PRIMARY KEY,
        RouteCode NVARCHAR(40) NOT NULL,
        AssignmentID INT NOT NULL,
        PlannedStart DATETIME2 NOT NULL,
        ActualStart DATETIME2 NULL,
        CompletedAt DATETIME2 NULL,
        CancelledAt DATETIME2 NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_DeliveryRoutes_Status DEFAULT (N'Planned'),
        CreatedBy NVARCHAR(100) NOT NULL,
        StartedBy NVARCHAR(100) NULL,
        CompletedBy NVARCHAR(100) NULL,
        CancelledBy NVARCHAR(100) NULL,
        CancellationNote NVARCHAR(500) NULL,
        Notes NVARCHAR(500) NOT NULL CONSTRAINT DF_DeliveryRoutes_Notes DEFAULT (N''),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_DeliveryRoutes_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_DeliveryRoutes_RouteCode UNIQUE (RouteCode),
        CONSTRAINT FK_DeliveryRoutes_Assignments FOREIGN KEY (AssignmentID)
            REFERENCES dbo.DriverVehicleAssignments(AssignmentID),
        CONSTRAINT CK_DeliveryRoutes_Status CHECK (Status IN (N'Planned', N'InProgress', N'Completed', N'Cancelled')),
        CONSTRAINT CK_DeliveryRoutes_Start CHECK
            ((Status IN (N'Planned', N'Cancelled') AND ActualStart IS NULL)
             OR (Status IN (N'InProgress', N'Completed') AND ActualStart IS NOT NULL)),
        CONSTRAINT CK_DeliveryRoutes_Completed CHECK
            ((Status = N'Completed' AND CompletedAt IS NOT NULL AND CompletedBy IS NOT NULL)
             OR (Status <> N'Completed' AND CompletedAt IS NULL AND CompletedBy IS NULL)),
        CONSTRAINT CK_DeliveryRoutes_Cancelled CHECK
            ((Status = N'Cancelled' AND CancelledAt IS NOT NULL AND CancelledBy IS NOT NULL)
             OR (Status <> N'Cancelled' AND CancelledAt IS NULL AND CancelledBy IS NULL))
    );
END;
GO

IF OBJECT_ID(N'dbo.RouteStops', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RouteStops
    (
        RouteStopID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RouteStops PRIMARY KEY,
        RouteID INT NOT NULL,
        OrderID INT NOT NULL,
        SequenceNumber INT NOT NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_RouteStops_Status DEFAULT (N'Pending'),
        IsOpen BIT NOT NULL CONSTRAINT DF_RouteStops_IsOpen DEFAULT (1),
        StartedAt DATETIME2 NULL,
        StartedBy NVARCHAR(100) NULL,
        CompletedAt DATETIME2 NULL,
        CompletedBy NVARCHAR(100) NULL,
        Note NVARCHAR(500) NOT NULL CONSTRAINT DF_RouteStops_Note DEFAULT (N''),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_RouteStops_CreatedAt DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_RouteStops_Routes FOREIGN KEY (RouteID)
            REFERENCES dbo.DeliveryRoutes(RouteID),
        CONSTRAINT FK_RouteStops_Orders FOREIGN KEY (OrderID)
            REFERENCES dbo.Orders(OrderID),
        CONSTRAINT UQ_RouteStops_Route_Order UNIQUE (RouteID, OrderID),
        CONSTRAINT UQ_RouteStops_Route_Sequence UNIQUE (RouteID, SequenceNumber),
        CONSTRAINT CK_RouteStops_Sequence CHECK (SequenceNumber > 0),
        CONSTRAINT CK_RouteStops_Status CHECK (Status IN (N'Pending', N'InProgress', N'Delivered', N'Failed', N'Cancelled')),
        CONSTRAINT CK_RouteStops_OpenState CHECK
            ((Status IN (N'Pending', N'InProgress') AND IsOpen = 1)
             OR (Status IN (N'Delivered', N'Failed', N'Cancelled') AND IsOpen = 0)),
        CONSTRAINT CK_RouteStops_Start CHECK
            ((Status IN (N'Pending', N'Cancelled') AND StartedAt IS NULL AND StartedBy IS NULL)
             OR (Status IN (N'InProgress', N'Delivered', N'Failed') AND StartedAt IS NOT NULL AND StartedBy IS NOT NULL)),
        CONSTRAINT CK_RouteStops_Complete CHECK
            ((Status IN (N'Delivered', N'Failed', N'Cancelled') AND CompletedAt IS NOT NULL AND CompletedBy IS NOT NULL)
             OR (Status IN (N'Pending', N'InProgress') AND CompletedAt IS NULL AND CompletedBy IS NULL))
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_RouteStops_OneOpenRoutePerOrder' AND object_id = OBJECT_ID(N'dbo.RouteStops'))
    CREATE UNIQUE INDEX UX_RouteStops_OneOpenRoutePerOrder ON dbo.RouteStops(OrderID) WHERE IsOpen = 1;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_DeliveryRoutes_Assignment_Status_PlannedStart' AND object_id = OBJECT_ID(N'dbo.DeliveryRoutes'))
    CREATE INDEX IX_DeliveryRoutes_Assignment_Status_PlannedStart
        ON dbo.DeliveryRoutes(AssignmentID, Status, PlannedStart DESC);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RouteStops_Route_Status_Sequence' AND object_id = OBJECT_ID(N'dbo.RouteStops'))
    CREATE INDEX IX_RouteStops_Route_Status_Sequence
        ON dbo.RouteStops(RouteID, Status, SequenceNumber)
        INCLUDE (OrderID, IsOpen, CompletedAt);
GO
