IF DB_ID(N'LogisticsDesktopDB') IS NULL
    THROW 51000, 'Database LogisticsDesktopDB does not exist. Run Database/CreateDatabase.sql first.', 1;
GO

USE [LogisticsDesktopDB];
GO

IF OBJECT_ID(N'dbo.UserAccounts', N'U') IS NULL
    THROW 51001, 'Table dbo.UserAccounts does not exist. Run the user account migration first.', 1;
GO

-- Existing password hashes keep their stored iteration count. This updates the SQL default only.
DECLARE @constraintName sysname;

SELECT @constraintName = defaultConstraint.name
FROM sys.default_constraints AS defaultConstraint
INNER JOIN sys.columns AS tableColumn
    ON tableColumn.object_id = defaultConstraint.parent_object_id
    AND tableColumn.column_id = defaultConstraint.parent_column_id
WHERE defaultConstraint.parent_object_id = OBJECT_ID(N'dbo.UserAccounts')
    AND tableColumn.name = N'PasswordIterations';

IF @constraintName IS NOT NULL
BEGIN
    DECLARE @dropConstraintSql nvarchar(4000) =
        N'ALTER TABLE dbo.UserAccounts DROP CONSTRAINT ' + QUOTENAME(@constraintName) + N';';
    EXEC sys.sp_executesql @dropConstraintSql;
END;

ALTER TABLE dbo.UserAccounts
    ADD CONSTRAINT DF_UserAccounts_PasswordIterations
    DEFAULT (600000) FOR PasswordIterations;
GO
