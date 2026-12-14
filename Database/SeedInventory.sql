USE [LogisticsDesktopDB];
GO
SET XACT_ABORT ON;

DECLARE @WarehouseSeed TABLE
(
    WarehouseCode NVARCHAR(20) NOT NULL,
    WarehouseName NVARCHAR(100) NOT NULL,
    Address NVARCHAR(255) NOT NULL
);

INSERT INTO @WarehouseSeed (WarehouseCode, WarehouseName, Address)
VALUES
    (N'CN-HCM', N'Kho trung tâm TP. Hồ Chí Minh', N'Quận 12, TP. Hồ Chí Minh'),
    (N'CN-HN', N'Kho trung chuyển Hà Nội', N'Quận Long Biên, Hà Nội');

UPDATE warehouse
SET WarehouseName = seed.WarehouseName,
    Address = seed.Address,
    IsActive = 1
FROM dbo.Warehouses AS warehouse
INNER JOIN @WarehouseSeed AS seed ON seed.WarehouseCode = warehouse.WarehouseCode;

INSERT INTO dbo.Warehouses (WarehouseCode, WarehouseName, Address)
SELECT seed.WarehouseCode, seed.WarehouseName, seed.Address
FROM @WarehouseSeed AS seed
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.Warehouses AS warehouse
    WHERE warehouse.WarehouseCode = seed.WarehouseCode
);

DECLARE @ItemSeed TABLE
(
    SKU NVARCHAR(50) NOT NULL,
    ItemName NVARCHAR(150) NOT NULL,
    Category NVARCHAR(100) NOT NULL,
    Unit NVARCHAR(20) NOT NULL,
    ReorderLevel DECIMAL(18,3) NOT NULL
);

INSERT INTO @ItemSeed (SKU, ItemName, Category, Unit, ReorderLevel)
VALUES
    (N'BOX-S', N'Thùng carton cỡ nhỏ', N'Đóng gói', N'Cái', 20),
    (N'BOX-M', N'Thùng carton cỡ vừa', N'Đóng gói', N'Cái', 20),
    (N'BOX-L', N'Thùng carton cỡ lớn', N'Đóng gói', N'Cái', 10),
    (N'TAPE-01', N'Băng keo đóng hàng', N'Đóng gói', N'Cuộn', 15),
    (N'AIR-01', N'Túi khí chống sốc', N'Đóng gói', N'Túi', 30),
    (N'LABEL-01', N'Giấy in nhãn vận đơn', N'Văn phòng phẩm', N'Xấp', 10),
    (N'GLOVE-01', N'Găng tay bảo hộ', N'Bảo hộ lao động', N'Đôi', 10),
    (N'SCALE-01', N'Cân điện tử để bàn', N'Thiết bị', N'Cái', 2);

UPDATE item
SET ItemName = seed.ItemName,
    Category = seed.Category,
    Unit = seed.Unit,
    ReorderLevel = seed.ReorderLevel,
    IsActive = 1
FROM dbo.InventoryItems AS item
INNER JOIN @ItemSeed AS seed ON seed.SKU = item.SKU;

INSERT INTO dbo.InventoryItems (SKU, ItemName, Category, Unit, ReorderLevel)
SELECT seed.SKU, seed.ItemName, seed.Category, seed.Unit, seed.ReorderLevel
FROM @ItemSeed AS seed
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.InventoryItems AS item WHERE item.SKU = seed.SKU
);

DECLARE @OpeningStock TABLE
(
    WarehouseCode NVARCHAR(20) NOT NULL,
    SKU NVARCHAR(50) NOT NULL,
    Quantity DECIMAL(18,3) NOT NULL,
    UnitCost DECIMAL(18,2) NOT NULL
);

INSERT INTO @OpeningStock (WarehouseCode, SKU, Quantity, UnitCost)
VALUES
    (N'CN-HCM', N'BOX-S', 120, 4500),
    (N'CN-HCM', N'BOX-M', 85, 6500),
    (N'CN-HCM', N'BOX-L', 42, 9000),
    (N'CN-HCM', N'TAPE-01', 8, 18000),
    (N'CN-HCM', N'AIR-01', 210, 1200),
    (N'CN-HCM', N'LABEL-01', 35, 25000),
    (N'CN-HCM', N'GLOVE-01', 27, 16000),
    (N'CN-HCM', N'SCALE-01', 4, 350000),
    (N'CN-HN', N'BOX-S', 65, 4500),
    (N'CN-HN', N'BOX-M', 54, 6500),
    (N'CN-HN', N'BOX-L', 18, 9000),
    (N'CN-HN', N'TAPE-01', 23, 18000),
    (N'CN-HN', N'AIR-01', 95, 1200),
    (N'CN-HN', N'LABEL-01', 7, 25000),
    (N'CN-HN', N'GLOVE-01', 16, 16000),
    (N'CN-HN', N'SCALE-01', 2, 350000);

BEGIN TRY
    BEGIN TRANSACTION;

    ;WITH SeedRows AS
    (
        SELECT warehouse.WarehouseID, item.ItemID, opening.Quantity, opening.UnitCost,
               CONVERT(NVARCHAR(60), N'OPEN-' + opening.WarehouseCode + N'-' + opening.SKU) AS ReferenceNumber
        FROM @OpeningStock AS opening
        INNER JOIN dbo.Warehouses AS warehouse ON warehouse.WarehouseCode = opening.WarehouseCode
        INNER JOIN dbo.InventoryItems AS item ON item.SKU = opening.SKU
    )
    INSERT INTO dbo.WarehouseInventory (WarehouseID, ItemID, Quantity)
    SELECT seed.WarehouseID, seed.ItemID, 0
    FROM SeedRows AS seed
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.WarehouseInventory AS stock
        WHERE stock.WarehouseID = seed.WarehouseID AND stock.ItemID = seed.ItemID
    );

    ;WITH SeedRows AS
    (
        SELECT warehouse.WarehouseID, item.ItemID, opening.Quantity, opening.UnitCost,
               CONVERT(NVARCHAR(60), N'OPEN-' + opening.WarehouseCode + N'-' + opening.SKU) AS ReferenceNumber
        FROM @OpeningStock AS opening
        INNER JOIN dbo.Warehouses AS warehouse ON warehouse.WarehouseCode = opening.WarehouseCode
        INNER JOIN dbo.InventoryItems AS item ON item.SKU = opening.SKU
    )
    UPDATE stock
    SET Quantity = stock.Quantity + seed.Quantity,
        UpdatedAt = SYSUTCDATETIME()
    FROM dbo.WarehouseInventory AS stock
    INNER JOIN SeedRows AS seed
        ON seed.WarehouseID = stock.WarehouseID AND seed.ItemID = stock.ItemID
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.InventoryMovements AS movement
        WHERE movement.ReferenceNumber = seed.ReferenceNumber
    );

    ;WITH SeedRows AS
    (
        SELECT warehouse.WarehouseID, item.ItemID, opening.Quantity, opening.UnitCost,
               CONVERT(NVARCHAR(60), N'OPEN-' + opening.WarehouseCode + N'-' + opening.SKU) AS ReferenceNumber
        FROM @OpeningStock AS opening
        INNER JOIN dbo.Warehouses AS warehouse ON warehouse.WarehouseCode = opening.WarehouseCode
        INNER JOIN dbo.InventoryItems AS item ON item.SKU = opening.SKU
    )
    INSERT INTO dbo.InventoryMovements
        (ReferenceNumber, WarehouseID, ItemID, MovementType, Quantity, UnitCost, Note, CreatedBy)
    SELECT seed.ReferenceNumber, seed.WarehouseID, seed.ItemID, N'Inbound', seed.Quantity,
           seed.UnitCost, N'Số dư đầu kỳ dữ liệu mẫu', N'System seed'
    FROM SeedRows AS seed
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.InventoryMovements AS movement
        WHERE movement.ReferenceNumber = seed.ReferenceNumber
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
