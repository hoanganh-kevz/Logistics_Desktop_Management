# Logistics Desktop

Ứng dụng Windows Forms quản lý khách hàng và đơn hàng vận chuyển, viết bằng C#/.NET 10 LTS theo kiến trúc GUI – BLL – DAL – DTO.

## Yêu cầu môi trường

- .NET 10 SDK.
- Visual Studio 2026 (18.0+) để được hỗ trợ chính thức khi build target `net10.0` và dùng Windows Forms Designer.
- SQL Server hoặc SQL Server LocalDB.

## Chạy ứng dụng

1. Mở `Database/CreateDatabase.sql` trong SQL Server Management Studio và chạy script để tạo/cập nhật `LogisticsDesktopDB`.
2. Chạy `Database/SeedData.sql` để thêm dữ liệu demo. Script có thể chạy lại mà không nhân đôi các bản ghi demo.
3. Mặc định, ứng dụng dùng Windows Authentication với `(localdb)\MSSQLLocalDB`. Nếu dùng instance khác, đặt biến môi trường `LOGISTICS_SQLSERVER_CONNECTION_STRING`, ví dụ:

   ```text
   Server=localhost\SQLEXPRESS;Database=LogisticsDesktopDB;Integrated Security=True;TrustServerCertificate=True;
   ```

4. Mở `LogisticsDesktop.slnx` bằng Visual Studio 2026 (18.0+), chọn `LogisticsDesktop.GUI` làm startup project và chạy ứng dụng. Có thể mở từng Form bằng **View Designer** trong Solution Explorer.

Có thể build solution bằng lệnh `dotnet build LogisticsDesktop.slnx` sau khi cài .NET 10 SDK.

## Hiển thị tiếng Việt

WinForms/.NET xử lý chuỗi Unicode sẵn nên không cần cài thêm package mã hóa. Giao diện dùng font Segoe UI, còn dữ liệu tên/địa chỉ được lưu bằng cột SQL Server `NVARCHAR` và tham số ADO.NET `NVarChar`. Script seed dựng ký tự có dấu bằng `NCHAR` để tránh lỗi khi chạy bằng công cụ có code page đầu vào khác UTF-8. Nếu dữ liệu demo cũ bị lỗi dấu, chạy lại `Database/SeedData.sql` để cập nhật các bản ghi demo.

## Các project

- **LogisticsDesktop.GUI**: các Windows Form và điều hướng; gọi BLL, không chứa câu lệnh SQL.
- **LogisticsDesktop.BLL**: kiểm tra dữ liệu đầu vào và điều phối các thao tác nghiệp vụ qua repository.
- **LogisticsDesktop.DAL**: kết nối SQL Server bằng ADO.NET `Microsoft.Data.SqlClient`; tất cả truy vấn đều dùng tham số.
- **LogisticsDesktop.DTO**: mô hình `Customer`, `Order`, `Driver`, `OrderStatusHistory` và trạng thái đơn hàng.
- **Database**: script tạo/cập nhật database, bảng, khóa và dữ liệu demo.

Project references: GUI → BLL/DTO, BLL → DAL/DTO, DAL → DTO.

## Phân công nhóm

- **Nhóm trưởng**: BLL, DTO và tích hợp hệ thống.
- **Thành viên 2**: DAL và SQL Server.
- **Thành viên 3**: `FrmCustomer`.
- **Thành viên 4**: `FrmOrder`.
- **Thành viên 5**: `FrmMain`.

Không commit connection string chứa mật khẩu hoặc thông tin bí mật. Dùng biến môi trường `LOGISTICS_SQLSERVER_CONNECTION_STRING` khi cần cấu hình riêng.
