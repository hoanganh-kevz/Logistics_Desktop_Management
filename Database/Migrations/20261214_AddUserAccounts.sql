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
