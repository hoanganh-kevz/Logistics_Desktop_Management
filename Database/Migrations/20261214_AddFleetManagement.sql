USE [LogisticsDesktopDB];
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
