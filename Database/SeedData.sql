USE LogisticsDesktopDB;
GO

INSERT INTO Customers (CustomerName, Phone, Email, Address)
VALUES
(N'Nguyễn Văn An', '0901234567', 'an@gmail.com', N'Thủ Đức'),
(N'Trần Thị Bình', '0912345678', 'binh@gmail.com', N'Quận 12'),
(N'Lê Văn Cường', '0923456789', 'cuong@gmail.com', N'Gò Vấp');
GO

INSERT INTO Orders (CustomerID, DeliveryAddress, Status, TotalAmount)
VALUES
(1, N'Thủ Đức', N'Đang xử lý', 1500000),
(2, N'Quận 12', N'Đã giao', 2500000),
(3, N'Gò Vấp', N'Đang giao', 1800000);
GO
