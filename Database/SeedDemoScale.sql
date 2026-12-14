USE [LogisticsDesktopDB];
GO

SET NOCOUNT ON;

-- Run CreateDatabase.sql and SeedData.sql first. This script adds 497 customers,
-- 98 drivers and 997 orders to the three named sample customers/drivers/orders,
-- resulting in approximately 500 customers, 100 drivers and 1,000 sample orders.
-- Stable demo keys make the script safe to run more than once.

DECLARE @Surnames TABLE (SequenceNumber INT PRIMARY KEY, NameValue NVARCHAR(30) NOT NULL);
INSERT INTO @Surnames (SequenceNumber, NameValue)
VALUES
    (1, N'Nguyễn'), (2, N'Trần'), (3, N'Lê'), (4, N'Phạm'), (5, N'Hoàng'),
    (6, N'Huỳnh'), (7, N'Phan'), (8, N'Vũ'), (9, N'Võ'), (10, N'Đặng'),
    (11, N'Bùi'), (12, N'Đỗ'), (13, N'Hồ'), (14, N'Ngô'), (15, N'Dương');

DECLARE @MiddleNames TABLE (SequenceNumber INT PRIMARY KEY, NameValue NVARCHAR(30) NOT NULL);
INSERT INTO @MiddleNames (SequenceNumber, NameValue)
VALUES
    (1, N'Văn'), (2, N'Thị'), (3, N'Minh'), (4, N'Ngọc'), (5, N'Gia'),
    (6, N'Đức'), (7, N'Hoàng'), (8, N'Thùy'), (9, N'Thanh'), (10, N'Nhật'),
    (11, N'Bảo'), (12, N'Hữu');

DECLARE @GivenNames TABLE (SequenceNumber INT PRIMARY KEY, NameValue NVARCHAR(30) NOT NULL);
INSERT INTO @GivenNames (SequenceNumber, NameValue)
VALUES
    (1, N'An'), (2, N'Bình'), (3, N'Cường'), (4, N'Dũng'), (5, N'Hà'),
    (6, N'Hạnh'), (7, N'Hiếu'), (8, N'Hoa'), (9, N'Hùng'), (10, N'Khanh'),
    (11, N'Lan'), (12, N'Long'), (13, N'Mai'), (14, N'Nam'), (15, N'Phúc'),
    (16, N'Trang'), (17, N'Tuấn'), (18, N'Vy');

DECLARE @Addresses TABLE (SequenceNumber INT PRIMARY KEY, AddressValue NVARCHAR(255) NOT NULL);
INSERT INTO @Addresses (SequenceNumber, AddressValue)
VALUES
    (1, N'Quận 1, TP. Hồ Chí Minh'),
    (2, N'Quận 3, TP. Hồ Chí Minh'),
    (3, N'Quận 7, TP. Hồ Chí Minh'),
    (4, N'Gò Vấp, TP. Hồ Chí Minh'),
    (5, N'Thủ Đức, TP. Hồ Chí Minh'),
    (6, N'Quận Bình Thạnh, TP. Hồ Chí Minh');

;WITH Digits AS
(
    SELECT NumberValue
    FROM (VALUES (0), (1), (2), (3), (4), (5), (6), (7), (8), (9)) AS ValuesTable(NumberValue)
),
Numbered AS
(
    SELECT TOP (497)
        ROW_NUMBER() OVER (ORDER BY digit1.NumberValue, digit2.NumberValue, digit3.NumberValue) AS SequenceNumber
    FROM Digits AS digit1
    CROSS JOIN Digits AS digit2
    CROSS JOIN Digits AS digit3
)
INSERT INTO dbo.Customers (CustomerName, Phone, Email, Address)
SELECT
    CONCAT(surname.NameValue, N' ', middleName.NameValue, N' ', givenName.NameValue),
    CONCAT(N'090', RIGHT(N'0000000' + CONVERT(NVARCHAR(7), numbered.SequenceNumber), 7)),
    CONCAT(N'demo.customer.', RIGHT(N'0000' + CONVERT(NVARCHAR(4), numbered.SequenceNumber), 4), N'@example.test'),
    address.AddressValue
FROM Numbered AS numbered
INNER JOIN @Surnames AS surname
    ON surname.SequenceNumber = ((numbered.SequenceNumber - 1) % 15) + 1
INNER JOIN @MiddleNames AS middleName
    ON middleName.SequenceNumber = ((numbered.SequenceNumber * 7 - 1) % 12) + 1
INNER JOIN @GivenNames AS givenName
    ON givenName.SequenceNumber = ((numbered.SequenceNumber * 11 - 1) % 18) + 1
INNER JOIN @Addresses AS address
    ON address.SequenceNumber = (numbered.SequenceNumber % 6) + 1
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Customers AS existingCustomer
    WHERE existingCustomer.Email = CONCAT(
        N'demo.customer.', RIGHT(N'0000' + CONVERT(NVARCHAR(4), numbered.SequenceNumber), 4), N'@example.test')
);

DECLARE @DriverNumber INT = 3;
DECLARE @DriverSuffix NVARCHAR(4);
DECLARE @DriverName NVARCHAR(100);
DECLARE @DriverPhone NVARCHAR(20);
DECLARE @DriverLicense NVARCHAR(50);

WHILE @DriverNumber <= 100
BEGIN
    SET @DriverSuffix = RIGHT(N'0000' + CONVERT(NVARCHAR(4), @DriverNumber), 4);
    SET @DriverName = CONCAT(N'Tài xế Demo ', RIGHT(N'000' + CONVERT(NVARCHAR(3), @DriverNumber), 3));
    SET @DriverPhone = CONCAT(N'0918', RIGHT(N'000000' + CONVERT(NVARCHAR(6), @DriverNumber), 6));
    SET @DriverLicense = CONCAT(N'DL-DEMO-', @DriverSuffix);

    IF EXISTS (SELECT 1 FROM dbo.Drivers WHERE LicenseNumber = @DriverLicense)
    BEGIN
        UPDATE dbo.Drivers
        SET FullName = @DriverName, PhoneNumber = @DriverPhone, IsActive = 1
        WHERE LicenseNumber = @DriverLicense;
    END;
    ELSE
    BEGIN
        INSERT INTO dbo.Drivers (FullName, PhoneNumber, LicenseNumber, IsActive)
        VALUES (@DriverName, @DriverPhone, @DriverLicense, 1);
    END;

    SET @DriverNumber += 1;
END;

DECLARE @BulkCustomers TABLE
(
    SequenceNumber INT PRIMARY KEY,
    CustomerID INT NOT NULL,
    CustomerName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    Address NVARCHAR(255) NOT NULL
);

INSERT INTO @BulkCustomers (SequenceNumber, CustomerID, CustomerName, Phone, Address)
SELECT
    TRY_CONVERT(INT, SUBSTRING(customer.Email, 15, 4)),
    customer.CustomerID,
    customer.CustomerName,
    customer.Phone,
    customer.Address
FROM dbo.Customers AS customer
WHERE customer.Email LIKE N'demo.customer.[0-9][0-9][0-9][0-9]@example.test'
  AND TRY_CONVERT(INT, SUBSTRING(customer.Email, 15, 4)) BETWEEN 1 AND 497;

IF (SELECT COUNT(*) FROM @BulkCustomers) < 497
BEGIN
    ;THROW 50001, 'Bulk demo customers are incomplete. Re-run SeedDemoScale.sql.', 1;
END;

DECLARE @BulkDrivers TABLE (SequenceNumber INT PRIMARY KEY, DriverID INT NOT NULL);
INSERT INTO @BulkDrivers (SequenceNumber, DriverID)
SELECT
    TRY_CONVERT(INT, SUBSTRING(driver.LicenseNumber, 9, 4)),
    driver.DriverID
FROM dbo.Drivers AS driver
WHERE driver.LicenseNumber LIKE N'DL-DEMO-[0-9][0-9][0-9][0-9]'
  AND TRY_CONVERT(INT, SUBSTRING(driver.LicenseNumber, 9, 4)) BETWEEN 3 AND 100;

IF (SELECT COUNT(*) FROM @BulkDrivers) < 98
BEGIN
    ;THROW 50002, 'Bulk demo drivers are incomplete. Re-run SeedDemoScale.sql.', 1;
END;

;WITH Digits AS
(
    SELECT NumberValue
    FROM (VALUES (0), (1), (2), (3), (4), (5), (6), (7), (8), (9)) AS ValuesTable(NumberValue)
),
Numbered AS
(
    SELECT TOP (997)
        ROW_NUMBER() OVER (ORDER BY digit1.NumberValue, digit2.NumberValue, digit3.NumberValue) AS SequenceNumber
    FROM Digits AS digit1
    CROSS JOIN Digits AS digit2
    CROSS JOIN Digits AS digit3
)
INSERT INTO dbo.Orders
(
    OrderCode, CustomerID, DriverID, OrderDate, PickupAddress, DeliveryAddress,
    RecipientName, RecipientPhone, WeightKg, Status, ShippingFee
)
SELECT
    orderCode.OrderCode,
    customer.CustomerID,
    driver.DriverID,
    orderDetails.OrderDate,
    customer.Address,
    address.AddressValue,
    customer.CustomerName,
    customer.Phone,
    CONVERT(DECIMAL(12,3), 0.5 + (numbered.SequenceNumber % 250) / 10.0),
    orderDetails.Status,
    CONVERT(DECIMAL(18,2), 12000 + (numbered.SequenceNumber % 20) * 5000)
FROM Numbered AS numbered
CROSS APPLY
(
    SELECT CONCAT(N'DEMO-BULK-', RIGHT(N'000000' + CONVERT(NVARCHAR(6), numbered.SequenceNumber), 6)) AS OrderCode
) AS orderCode
INNER JOIN @BulkCustomers AS customer
    ON customer.SequenceNumber = ((numbered.SequenceNumber - 1) % 497) + 1
INNER JOIN @BulkDrivers AS driver
    ON driver.SequenceNumber = ((numbered.SequenceNumber - 1) % 98) + 3
INNER JOIN @Addresses AS address
    ON address.SequenceNumber = (numbered.SequenceNumber % 6) + 1
CROSS APPLY
(
    SELECT
        DATEADD(MINUTE, -(numbered.SequenceNumber % 1440),
            DATEADD(DAY, -1 - (numbered.SequenceNumber % 364), SYSUTCDATETIME())) AS OrderDate,
        CASE numbered.SequenceNumber % 5
            WHEN 0 THEN N'Pending'
            WHEN 1 THEN N'Confirmed'
            WHEN 2 THEN N'InTransit'
            WHEN 3 THEN N'Delivered'
            ELSE N'Cancelled'
        END AS Status
) AS orderDetails
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Orders AS existingOrder
    WHERE existingOrder.OrderCode = orderCode.OrderCode
);

-- Add a plausible status timeline for reports. Notes act as idempotency keys for these seed events.
INSERT INTO dbo.OrderStatusHistory (OrderID, PreviousStatus, NewStatus, ChangedAt, Note)
SELECT orderRow.OrderID, NULL, N'Pending', DATEADD(MINUTE, 5, orderRow.OrderDate), N'Demo bulk: tạo đơn'
FROM dbo.Orders AS orderRow
WHERE orderRow.OrderCode LIKE N'DEMO-BULK-%'
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.OrderStatusHistory AS history
      WHERE history.OrderID = orderRow.OrderID AND history.Note = N'Demo bulk: tạo đơn'
  );

INSERT INTO dbo.OrderStatusHistory (OrderID, PreviousStatus, NewStatus, ChangedAt, Note)
SELECT orderRow.OrderID, N'Pending', N'Confirmed', DATEADD(MINUTE, 30, orderRow.OrderDate), N'Demo bulk: xác nhận đơn'
FROM dbo.Orders AS orderRow
WHERE orderRow.OrderCode LIKE N'DEMO-BULK-%'
  AND orderRow.Status IN (N'Confirmed', N'InTransit', N'Delivered')
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.OrderStatusHistory AS history
      WHERE history.OrderID = orderRow.OrderID AND history.Note = N'Demo bulk: xác nhận đơn'
  );

INSERT INTO dbo.OrderStatusHistory (OrderID, PreviousStatus, NewStatus, ChangedAt, Note)
SELECT orderRow.OrderID, N'Confirmed', N'InTransit', DATEADD(MINUTE, 60, orderRow.OrderDate), N'Demo bulk: bắt đầu giao'
FROM dbo.Orders AS orderRow
WHERE orderRow.OrderCode LIKE N'DEMO-BULK-%'
  AND orderRow.Status IN (N'InTransit', N'Delivered')
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.OrderStatusHistory AS history
      WHERE history.OrderID = orderRow.OrderID AND history.Note = N'Demo bulk: bắt đầu giao'
  );

INSERT INTO dbo.OrderStatusHistory (OrderID, PreviousStatus, NewStatus, ChangedAt, Note)
SELECT orderRow.OrderID, N'InTransit', N'Delivered', DATEADD(MINUTE, 90, orderRow.OrderDate), N'Demo bulk: giao thành công'
FROM dbo.Orders AS orderRow
WHERE orderRow.OrderCode LIKE N'DEMO-BULK-%'
  AND orderRow.Status = N'Delivered'
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.OrderStatusHistory AS history
      WHERE history.OrderID = orderRow.OrderID AND history.Note = N'Demo bulk: giao thành công'
  );

INSERT INTO dbo.OrderStatusHistory (OrderID, PreviousStatus, NewStatus, ChangedAt, Note)
SELECT orderRow.OrderID, N'Pending', N'Cancelled', DATEADD(MINUTE, 30, orderRow.OrderDate), N'Demo bulk: hủy đơn'
FROM dbo.Orders AS orderRow
WHERE orderRow.OrderCode LIKE N'DEMO-BULK-%'
  AND orderRow.Status = N'Cancelled'
  AND NOT EXISTS
  (
      SELECT 1 FROM dbo.OrderStatusHistory AS history
      WHERE history.OrderID = orderRow.OrderID AND history.Note = N'Demo bulk: hủy đơn'
  );

SELECT N'Khách hàng demo' AS RecordType, COUNT_BIG(*) AS RecordCount
FROM dbo.Customers
WHERE Email IN (N'an@example.test', N'binh@example.test', N'cuong@example.test')
   OR Email LIKE N'demo.customer.[0-9][0-9][0-9][0-9]@example.test'
UNION ALL
SELECT N'Tài xế demo', COUNT_BIG(*)
FROM dbo.Drivers
WHERE LicenseNumber LIKE N'DL-DEMO-[0-9][0-9][0-9][0-9]'
UNION ALL
SELECT N'Đơn hàng demo', COUNT_BIG(*)
FROM dbo.Orders
WHERE OrderCode IN (N'DEMO-0001', N'DEMO-0002', N'DEMO-0003')
   OR OrderCode LIKE N'DEMO-BULK-%';
GO
