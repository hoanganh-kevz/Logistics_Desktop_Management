# Phụ lục A – Hướng dẫn cài đặt và chạy thử

Tài liệu này dùng cho người chấm hoặc thành viên nhóm muốn chạy ứng dụng từ mã nguồn. Các bước dưới đây giả định môi trường Windows và một database thử nghiệm riêng.

## A.1. Chuẩn bị

- Cài Visual Studio 2022 17.8 trở lên với workload .NET desktop và .NET Framework 4.8 Developer Pack.
- Nếu build từ terminal, cài .NET SDK 8; đây là compiler/build tools, còn ứng dụng target .NET Framework 4.8.
- Cài SQL Server hoặc SQL Server LocalDB; dùng SQL Server Management Studio để chạy script.
- Clone repository và mở `LogisticsDesktop.sln` trong Visual Studio.
- Kiểm tra instance SQL Server sẽ dùng. Ứng dụng mặc định kết nối `(localdb)\MSSQLLocalDB` bằng Windows Authentication.

## A.2. Tạo database và dữ liệu mẫu

Trong SQL Server Management Studio, kết nối **đúng instance mà ứng dụng sẽ dùng**, rồi chạy các file theo thứ tự:

1. [`Database/CreateDatabase.sql`](../Database/CreateDatabase.sql): tạo `LogisticsDesktopDB` và các bảng nghiệp vụ.
2. [`Database/SeedData.sql`](../Database/SeedData.sql): dữ liệu khách hàng, tài xế, đơn hàng cơ bản.
3. [`Database/SeedDemoScale.sql`](../Database/SeedDemoScale.sql): dữ liệu thực hành quy mô nhỏ, khoảng 50 khách hàng, 50 tài xế và 100 đơn hàng.
4. [`Database/SeedInventory.sql`](../Database/SeedInventory.sql): kho, mặt hàng và tồn đầu kỳ.
5. [`Database/SeedFleet.sql`](../Database/SeedFleet.sql): phương tiện, phân công và lịch bảo trì mẫu.
6. [`Database/SeedDispatch.sql`](../Database/SeedDispatch.sql): một tuyến giao mẫu để thử màn hình điều phối.

Nếu database đã có dữ liệu cần giữ, sao lưu trước khi chạy script. Các file trong [`Database/Migrations`](../Database/Migrations) dành cho việc nâng cấp database cũ; database mới chỉ cần `CreateDatabase.sql` và các script seed ở trên.

## A.3. Cấu hình kết nối

Với LocalDB mặc định, không cần tạo file cấu hình. Nếu dùng instance khác, đặt biến môi trường `LOGISTICS_SQLSERVER_CONNECTION_STRING`. Ví dụ trong PowerShell cho phiên chạy hiện tại:

```powershell
$env:LOGISTICS_SQLSERVER_CONNECTION_STRING = 'Server=.\SQLEXPRESS;Database=LogisticsDesktopDB;Integrated Security=True;TrustServerCertificate=True;'
```

Nếu chạy từ Visual Studio, đặt biến ở mức User rồi **đóng và mở lại Visual Studio**:

```powershell
[Environment]::SetEnvironmentVariable('LOGISTICS_SQLSERVER_CONNECTION_STRING', 'Server=.\SQLEXPRESS;Database=LogisticsDesktopDB;Integrated Security=True;TrustServerCertificate=True;', 'User')
```

Kiểm tra tên instance và tên database trong chuỗi kết nối. Không commit chuỗi kết nối chứa tài khoản hoặc mật khẩu thật.

## A.4. Build và đăng nhập

Trong Visual Studio, chọn `LogisticsDesktop.GUI` làm startup project rồi bấm **F5**. Có thể kiểm tra build bằng PowerShell:

```powershell
dotnet build LogisticsDesktop.sln
```

Chọn `LogisticsDesktop.GUI` làm startup project và bấm **F5** để chạy. Nếu chạy ngoài Visual Studio, mở `LogisticsDesktop.GUI/bin/Debug/net48/LogisticsDesktop.GUI.exe`. Nếu bảng tài khoản chưa có người dùng, màn hình đầu tiên cho phép **tạo tài khoản quản trị viên**. Nhập tên hiển thị, tên đăng nhập và mật khẩu do người chạy tự chọn. Không có mật khẩu mặc định được lưu trong source code. Sau đó đăng nhập bằng tài khoản vừa tạo.

## A.5. Kịch bản chạy thử nhanh

1. **Khách hàng:** mở Quản lý khách hàng, tìm theo tên hoặc số điện thoại, thêm một khách hàng thử nghiệm rồi cập nhật thông tin.
2. **Đơn hàng:** tạo đơn cho khách hàng vừa thêm, nhập người nhận, địa chỉ và trọng lượng; lưu rồi xem danh sách, kiện hàng và lịch sử trạng thái.
3. **Tài xế và đội xe:** mở các màn hình tương ứng, xem danh sách và phân công xe/tài xế nếu dữ liệu đáp ứng điều kiện.
4. **Kho:** kiểm tra tồn kho, thử một phiếu nhập hoặc xuất với số lượng hợp lệ.
5. **Điều phối:** chọn đơn đủ điều kiện, xe/tài xế đang sẵn sàng, lập tuyến và cập nhật kết quả một điểm giao.
6. **Báo cáo:** mở Báo cáo hoạt động, chọn khoảng ngày có dữ liệu mẫu, xem báo cáo và thử xuất CSV hoặc in RDLC.

Dùng dữ liệu thử nghiệm riêng khi thao tác sửa/xóa. Một số thay đổi bị chặn nếu đơn đã nằm trên tuyến hoặc xe/tài xế đang có phân công còn hiệu lực; đây là các quy tắc giữ toàn vẹn dữ liệu.

## A.6. Vấn đề thường gặp

| Hiện tượng | Cách kiểm tra |
| --- | --- |
| Không kết nối được database | Kiểm tra SQL Server đang chạy, tên instance trong connection string và quyền Windows Authentication. |
| Báo thiếu bảng | Chạy `CreateDatabase.sql` trên đúng instance và đúng database mà ứng dụng đang kết nối. |
| Không thấy dữ liệu mẫu | Chạy các script seed theo thứ tự ở mục A.2, rồi mở lại màn hình. |
| Không mở được WinForms Designer | Mở `LogisticsDesktop.sln` bằng Visual Studio 2022 17.8 trở lên, cài workload .NET desktop và .NET Framework 4.8 Developer Pack, sau đó restore NuGet và build solution. |
| Báo cáo RDLC không hiển thị | Restore package NuGet, build lại project GUI và kiểm tra file `.rdlc` trong `LogisticsDesktop.GUI/Reports`. |

Trở về [README của dự án](../README.md).
