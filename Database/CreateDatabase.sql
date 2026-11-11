USE LogisticsDesktopDB;
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE Customers
    (
        CustomerID INT IDENTITY(1,1) PRIMARY KEY,
        CustomerName NVARCHAR(100) NOT NULL,
        Phone VARCHAR(20),
        Email VARCHAR(100),
        Address NVARCHAR(255)
    );
END
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE Orders
    (
        OrderID INT IDENTITY(1,1) PRIMARY KEY,
        CustomerID INT NOT NULL,
        OrderDate DATETIME2 DEFAULT GETDATE(),
        DeliveryAddress NVARCHAR(255),
        Status NVARCHAR(50),
        TotalAmount DECIMAL(18,2),

        CONSTRAINT FK_Orders_Customers
        FOREIGN KEY (CustomerID)
        REFERENCES Customers(CustomerID)
    );
END
GO
