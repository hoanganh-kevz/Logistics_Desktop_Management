USE [LogisticsDesktopDB];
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
