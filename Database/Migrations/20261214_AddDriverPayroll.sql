USE [LogisticsDesktopDB];
GO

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
