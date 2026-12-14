IF DB_ID(N'LogisticsDesktopDB') IS NULL
    THROW 51000, 'Database LogisticsDesktopDB does not exist. Run Database/CreateDatabase.sql first.', 1;
GO

USE [LogisticsDesktopDB];
GO

SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
GO

IF COL_LENGTH(N'dbo.Orders', N'ServiceType') IS NULL
    ALTER TABLE dbo.Orders ADD ServiceType NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Orders_ServiceType DEFAULT (N'Standard') WITH VALUES;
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
