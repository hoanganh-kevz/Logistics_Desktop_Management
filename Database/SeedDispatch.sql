USE [LogisticsDesktopDB];
GO
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
GO

BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM dbo.DeliveryRoutes WHERE RouteCode = N'DEMO-ROUTE-001')
BEGIN
    COMMIT TRANSACTION;
    SELECT N'Tuyến demo DEMO-ROUTE-001 đã tồn tại; không tạo bản ghi trùng.' AS SeedResult;
    RETURN;
END;

DECLARE @AssignmentID INT;
DECLARE @DriverID INT;
DECLARE @CapacityKg DECIMAL(12,3);

SELECT TOP (1)
    @AssignmentID = assignment.AssignmentID,
    @DriverID = assignment.DriverID,
    @CapacityKg = vehicle.CapacityKg
FROM dbo.DriverVehicleAssignments AS assignment WITH (UPDLOCK, HOLDLOCK)
INNER JOIN dbo.Drivers AS driver WITH (UPDLOCK, HOLDLOCK)
    ON driver.DriverID = assignment.DriverID
INNER JOIN dbo.Vehicles AS vehicle WITH (UPDLOCK, HOLDLOCK)
    ON vehicle.VehicleID = assignment.VehicleID
WHERE assignment.ReleasedAt IS NULL
  AND driver.IsActive = 1
  AND vehicle.Status = N'Available'
  AND NOT EXISTS
  (
      SELECT 1
      FROM dbo.DeliveryRoutes AS r WITH (UPDLOCK, HOLDLOCK)
      WHERE r.AssignmentID = assignment.AssignmentID
        AND r.Status IN (N'Planned', N'InProgress')
  )
ORDER BY vehicle.CapacityKg DESC, assignment.AssignmentID;

IF @AssignmentID IS NULL
BEGIN
    ROLLBACK TRANSACTION;
    SELECT N'Chưa có phân công xe/tài xế sẵn sàng; hãy chạy SeedFleet.sql trước.' AS SeedResult;
    RETURN;
END;

DECLARE @Stops TABLE
(
    SequenceNumber INT NOT NULL PRIMARY KEY,
    OrderID INT NOT NULL UNIQUE,
    WeightKg DECIMAL(12,3) NOT NULL
);

;WITH EligibleOrders AS
(
    SELECT TOP (20)
        orderRow.OrderID,
        COALESCE(packageWeight.ActualWeightKg, orderRow.WeightKg) AS WeightKg
    FROM dbo.Orders AS orderRow WITH (UPDLOCK, HOLDLOCK)
    OUTER APPLY
    (
        SELECT SUM(package.ActualWeightKg) AS ActualWeightKg
        FROM dbo.Packages AS package
        WHERE package.OrderID = orderRow.OrderID
    ) AS packageWeight
    WHERE orderRow.Status IN (N'Pending', N'Confirmed', N'InTransit')
      AND COALESCE(packageWeight.ActualWeightKg, orderRow.WeightKg) > 0
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.RouteStops AS stop WITH (UPDLOCK, HOLDLOCK)
          WHERE stop.OrderID = orderRow.OrderID AND stop.IsOpen = 1
      )
    ORDER BY COALESCE(packageWeight.ActualWeightKg, orderRow.WeightKg),
             orderRow.OrderDate, orderRow.OrderID
), OrdersWithRunningWeight AS
(
    SELECT OrderID, WeightKg,
           SUM(WeightKg) OVER
           (ORDER BY WeightKg, OrderID ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS RunningWeightKg
    FROM EligibleOrders
)
INSERT INTO @Stops (SequenceNumber, OrderID, WeightKg)
SELECT ROW_NUMBER() OVER (ORDER BY WeightKg, OrderID), OrderID, WeightKg
FROM OrdersWithRunningWeight
WHERE RunningWeightKg <= @CapacityKg;

IF NOT EXISTS (SELECT 1 FROM @Stops)
BEGIN
    ROLLBACK TRANSACTION;
    SELECT N'Không tìm thấy đơn đủ điều kiện và nằm trong tải trọng xe để tạo tuyến mẫu.' AS SeedResult;
    RETURN;
END;

DECLARE @RouteCode NVARCHAR(40) = N'DEMO-ROUTE-001';
DECLARE @RouteID INT;
DECLARE @PlannedStart DATETIME2 = DATEADD(HOUR, 1, SYSDATETIME());

INSERT INTO dbo.DeliveryRoutes
    (RouteCode, AssignmentID, PlannedStart, Status, CreatedBy, Notes)
VALUES
    (@RouteCode, @AssignmentID, @PlannedStart, N'Planned', N'System seed',
     N'Tuyến demo tạo tự động để thử chức năng điều phối.');

SET @RouteID = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO dbo.OrderStatusHistory (OrderID, PreviousStatus, NewStatus, ChangedAt, Note)
SELECT stops.OrderID, N'Pending', N'Confirmed', SYSUTCDATETIME(),
       N'Demo seed: xác nhận và đưa vào tuyến DEMO-ROUTE-001.'
FROM @Stops AS stops
INNER JOIN dbo.Orders AS orderRow ON orderRow.OrderID = stops.OrderID
WHERE orderRow.Status = N'Pending';

UPDATE orderRow
SET DriverID = @DriverID,
    Status = CASE WHEN orderRow.Status = N'Pending' THEN N'Confirmed' ELSE orderRow.Status END
FROM dbo.Orders AS orderRow
INNER JOIN @Stops AS stops ON stops.OrderID = orderRow.OrderID;

INSERT INTO dbo.RouteStops (RouteID, OrderID, SequenceNumber, Status, IsOpen)
SELECT @RouteID, stops.OrderID, stops.SequenceNumber, N'Pending', 1
FROM @Stops AS stops;

COMMIT TRANSACTION;

SELECT r.RouteCode, d.FullName AS DriverName,
       v.VehicleCode, v.LicensePlate,
       (SELECT COUNT(1) FROM dbo.RouteStops WHERE RouteID = @RouteID) AS StopCount,
       (SELECT SUM(WeightKg) FROM @Stops) AS TotalWeightKg,
       @CapacityKg AS VehicleCapacityKg,
       r.PlannedStart
FROM dbo.DeliveryRoutes AS r
INNER JOIN dbo.DriverVehicleAssignments AS a ON a.AssignmentID = r.AssignmentID
INNER JOIN dbo.Drivers AS d ON d.DriverID = a.DriverID
INNER JOIN dbo.Vehicles AS v ON v.VehicleID = a.VehicleID
WHERE r.RouteID = @RouteID;
GO
