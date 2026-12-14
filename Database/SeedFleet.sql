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

DECLARE @VehicleSeed TABLE
(
    VehicleCode NVARCHAR(20) NOT NULL,
    LicensePlate NVARCHAR(15) NOT NULL,
    VehicleType NVARCHAR(30) NOT NULL,
    MakeModel NVARCHAR(100) NOT NULL,
    CapacityKg DECIMAL(12,3) NOT NULL,
    OdometerKm DECIMAL(12,2) NOT NULL
);

INSERT INTO @VehicleSeed (VehicleCode, LicensePlate, VehicleType, MakeModel, CapacityKg, OdometerKm)
VALUES
    (N'DEMO-VEH-001', N'59M1-00001', N'Motorcycle', N'Honda Wave', 80, 12500),
    (N'DEMO-VEH-002', N'59M1-00002', N'Motorcycle', N'Yamaha Sirius', 80, 9800),
    (N'DEMO-VEH-003', N'59M1-00003', N'Motorcycle', N'Honda Future', 90, 15200),
    (N'DEMO-VEH-004', N'51D-10001', N'Van', N'Suzuki Carry', 750, 33800),
    (N'DEMO-VEH-005', N'51D-10002', N'Van', N'Thaco Towner', 900, 24500),
    (N'DEMO-VEH-006', N'51C-20001', N'Truck', N'Hino 3.5 tấn', 3500, 56400),
    (N'DEMO-VEH-007', N'51C-20002', N'Truck', N'Isuzu 1.9 tấn', 1900, 41200),
    (N'DEMO-VEH-008', N'51H-30001', N'ContainerTruck', N'Đầu kéo demo', 18000, 92400),
    (N'DEMO-VEH-009', N'51D-10003', N'Van', N'Suzuki Carry', 750, 18900),
    (N'DEMO-VEH-010', N'51C-20003', N'Truck', N'Isuzu 1.9 tấn', 1900, 27300);

INSERT INTO dbo.Vehicles
    (VehicleCode, LicensePlate, VehicleType, MakeModel, CapacityKg, OdometerKm, Status, Notes)
SELECT seed.VehicleCode, seed.LicensePlate, seed.VehicleType, seed.MakeModel,
       seed.CapacityKg, seed.OdometerKm, N'Available', N'Phương tiện dữ liệu mẫu'
FROM @VehicleSeed AS seed
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.Vehicles AS vehicle WHERE vehicle.VehicleCode = seed.VehicleCode
);

-- Phân công tối đa tám tài xế demo khác nhau cho tám xe đầu; script chạy lại không tạo phân công trùng.
;WITH DriverSlots AS
(
    SELECT TOP (8)
        ROW_NUMBER() OVER (ORDER BY driver.LicenseNumber) AS SlotNumber,
        driver.DriverID
    FROM dbo.Drivers AS driver
    WHERE driver.IsActive = 1
      AND driver.LicenseNumber LIKE N'DL-DEMO-[0-9][0-9][0-9][0-9]'
    ORDER BY driver.LicenseNumber
), VehicleSlots AS
(
    SELECT TOP (8)
        ROW_NUMBER() OVER (ORDER BY vehicle.VehicleCode) AS SlotNumber,
        vehicle.VehicleID
    FROM dbo.Vehicles AS vehicle
    WHERE vehicle.VehicleCode LIKE N'DEMO-VEH-[0-9][0-9][0-9]'
      AND vehicle.VehicleCode < N'DEMO-VEH-009'
      AND vehicle.Status = N'Available'
    ORDER BY vehicle.VehicleCode
)
INSERT INTO dbo.DriverVehicleAssignments (VehicleID, DriverID, AssignedBy, AssignmentNote)
SELECT vehicle.VehicleID, driver.DriverID, N'System seed', N'Phân công phương tiện demo'
FROM DriverSlots AS driver
INNER JOIN VehicleSlots AS vehicle ON vehicle.SlotNumber = driver.SlotNumber
WHERE NOT EXISTS
(
    SELECT 1 FROM dbo.DriverVehicleAssignments AS assignment
    WHERE assignment.ReleasedAt IS NULL
      AND (assignment.VehicleID = vehicle.VehicleID OR assignment.DriverID = driver.DriverID)
);

DECLARE @MaintenanceVehicleID INT =
    (SELECT VehicleID FROM dbo.Vehicles WHERE VehicleCode = N'DEMO-VEH-010');

IF @MaintenanceVehicleID IS NOT NULL
   AND NOT EXISTS
   (
       SELECT 1 FROM dbo.VehicleMaintenances
       WHERE VehicleID = @MaintenanceVehicleID AND Note = N'DEMO-SEED-SCHEDULED'
   )
BEGIN
    INSERT INTO dbo.VehicleMaintenances
        (VehicleID, MaintenanceType, Description, ServiceDate, OdometerKm, Cost,
         NextServiceDate, Status, RecordedBy, Note)
    SELECT @MaintenanceVehicleID, N'Periodic', N'Bảo dưỡng định kỳ và kiểm tra phanh',
           CONVERT(date, GETDATE()), vehicle.OdometerKm, 0,
           DATEADD(month, 3, CONVERT(date, GETDATE())), N'Scheduled', N'System seed', N'DEMO-SEED-SCHEDULED'
    FROM dbo.Vehicles AS vehicle
    WHERE vehicle.VehicleID = @MaintenanceVehicleID
      AND NOT EXISTS
      (
          SELECT 1 FROM dbo.DriverVehicleAssignments AS assignment
          WHERE assignment.VehicleID = vehicle.VehicleID AND assignment.ReleasedAt IS NULL
      );

    UPDATE dbo.Vehicles
    SET Status = N'Maintenance'
    WHERE VehicleID = @MaintenanceVehicleID
      AND EXISTS
      (
          SELECT 1 FROM dbo.VehicleMaintenances AS maintenance
          WHERE maintenance.VehicleID = @MaintenanceVehicleID
            AND maintenance.Status = N'Scheduled'
      );
END;
GO
