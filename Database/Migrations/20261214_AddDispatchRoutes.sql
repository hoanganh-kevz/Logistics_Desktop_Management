USE [LogisticsDesktopDB];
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
