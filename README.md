# Logistics Desktop

Ứng dụng Windows Forms quản lý khách hàng và đơn hàng vận chuyển, viết bằng C#/.NET 10 LTS theo kiến trúc GUI – BLL – DAL – DTO.

## Yêu cầu môi trường

- .NET 10 SDK.
- Visual Studio 2026 (18.0+) để được hỗ trợ chính thức khi build target `net10.0` và dùng Windows Forms Designer.
- SQL Server hoặc SQL Server LocalDB.

## Chạy ứng dụng

1. Mở `Database/CreateDatabase.sql` trong SQL Server Management Studio và chạy script để tạo/cập nhật `LogisticsDesktopDB`.
2. Chạy `Database/SeedData.sql` để thêm dữ liệu demo. Script có thể chạy lại mà không nhân đôi các bản ghi demo.
3. Chạy `Database/SeedDemoScale.sql` để tạo bộ dữ liệu lớn: tổng cộng khoảng 500 khách hàng, 100 tài xế và 1.000 đơn hàng demo. Mỗi đơn liên kết đến khách hàng và tài xế qua khóa ngoại; lịch sử trạng thái liên kết về đơn hàng. Script có khóa demo ổn định nên có thể chạy lại mà không nhân đôi dữ liệu. Script không tạo thanh toán MoMo giả.
4. Mặc định, ứng dụng dùng Windows Authentication với `(localdb)\MSSQLLocalDB`. Nếu dùng instance khác, đặt biến môi trường `LOGISTICS_SQLSERVER_CONNECTION_STRING`, ví dụ:

   ```text
   Server=localhost\SQLEXPRESS;Database=LogisticsDesktopDB;Integrated Security=True;TrustServerCertificate=True;
   ```

5. Mở `LogisticsDesktop.slnx` bằng Visual Studio 2026 (18.0+), chọn `LogisticsDesktop.GUI` làm startup project và chạy ứng dụng. Có thể mở từng Form bằng **View Designer** trong Solution Explorer.

## Thanh toán QR MoMo (Sandbox)

Ứng dụng tạo yêu cầu `captureWallet` cho **phí vận chuyển** của đơn được chọn, hiển thị QR do MoMo trả về và dùng API truy vấn giao dịch để cập nhật trạng thái. Cần chạy lại `Database/CreateDatabase.sql` để tạo bảng `dbo.Payments` trước khi mở màn hình đơn hàng. Cài MoMo Test và dùng tài khoản thử nghiệm MoMo để quét mã.

Nếu màn hình đối soát báo `Invalid object name 'dbo.Payments'`, hãy chạy lại `Database/CreateDatabase.sql` trên đúng database đang dùng. Nếu đặt `LOGISTICS_SQLSERVER_CONNECTION_STRING`, kiểm tra phần `Database=...` vì script mặc định tạo/cập nhật `LogisticsDesktopDB`.

Đặt thông tin Sandbox trong biến môi trường của Windows trước khi chạy ứng dụng; lấy các giá trị từ tài khoản MoMo for Business/Sandbox của nhóm. Không ghi khóa thật vào source code hoặc README:

```powershell
$env:MOMO_PARTNER_CODE = "<Partner Code Sandbox>"
$env:MOMO_ACCESS_KEY = "<Access Key Sandbox>"
$env:MOMO_SECRET_KEY = "<Secret Key Sandbox>"
# Có thể bỏ qua hai URL này cho bản desktop demo không có máy chủ nhận callback.
$env:MOMO_REDIRECT_URL = ""
$env:MOMO_IPN_URL = ""
# Mặc định là Sandbox; chỉ chuyển sang Production khi tài khoản được MoMo cấp thông tin và quyền tương ứng.
$env:MOMO_API_BASE_URL = "https://test-payment.momo.vn"
dotnet run --project LogisticsDesktop.GUI/LogisticsDesktop.GUI.csproj
```

Sau khi khách quét QR, bấm **Kiểm tra thanh toán** để gọi API truy vấn MoMo. Ứng dụng chỉ ghi nhận **Đã thanh toán** khi API trả về `0`, hoặc `9000` cho giao dịch một bước đang bật `autoCapture`; việc hiển thị hoặc quét QR tự nó không xác nhận đã trả tiền. Nếu yêu cầu tạo QR bị gián đoạn mạng, bấm tạo lại sẽ dùng lại mã yêu cầu đã lưu để tránh tạo giao dịch trùng.

Đây là tích hợp demo desktop với khóa Sandbox đọc từ biến môi trường và cập nhật kết quả thủ công. Không đưa khóa Production vào ứng dụng desktop phân phối cho khách hàng: bản vận hành thật cần backend giữ bí mật, endpoint HTTPS nhận IPN và quyền sử dụng QR Production do MoMo phê duyệt.

### Kịch bản demo và đối soát

1. Chạy lại `Database/CreateDatabase.sql` để bổ sung cột `PaidAt`. Chạy `Database/SeedData.sql` nếu cần dữ liệu demo trong cơ sở dữ liệu thử nghiệm.
2. Trong **Quản lý đơn hàng**, chọn một đơn chưa thanh toán, bấm **Thanh toán MoMo**, quét mã bằng app MoMo Test rồi bấm **Kiểm tra thanh toán**.
3. Về trang chính, mở **Đối soát MoMo**. Lọc ngày xác nhận và mã vận đơn. Kiểm tra số giao dịch, tổng phí đã thu và mã giao dịch. Ngày trên báo cáo dùng giờ của máy chạy ứng dụng.
4. Thử một đơn khác rồi ngắt mạng lúc tạo QR. Sau khi kết nối lại, đóng và mở lại màn hình thanh toán của đơn đó để gửi lại cùng mã yêu cầu. Nếu MoMo xác nhận QR hết hạn, đóng cửa sổ và chọn **Thanh toán MoMo** để tạo yêu cầu mới.

Báo cáo lấy thời điểm ứng dụng xác nhận giao dịch qua MoMo. Giao dịch đã thanh toán ở phiên bản cũ được chuyển thời điểm từ `UpdatedAt` sang `PaidAt` nếu có dữ liệu.

Có thể build solution bằng lệnh `dotnet build LogisticsDesktop.slnx` sau khi cài .NET 10 SDK.

## Hiển thị tiếng Việt

WinForms/.NET xử lý chuỗi Unicode sẵn nên không cần cài thêm package mã hóa. Giao diện dùng font Segoe UI, còn dữ liệu tên/địa chỉ được lưu bằng cột SQL Server `NVARCHAR` và tham số ADO.NET `NVarChar`. Script seed dựng ký tự có dấu bằng `NCHAR` để tránh lỗi khi chạy bằng công cụ có code page đầu vào khác UTF-8. Nếu dữ liệu demo cũ bị lỗi dấu, chạy lại `Database/SeedData.sql` để cập nhật các bản ghi demo.

## Các project

- **LogisticsDesktop.GUI**: các Windows Form và điều hướng; gọi BLL, không chứa câu lệnh SQL.
- **LogisticsDesktop.BLL**: kiểm tra dữ liệu đầu vào và điều phối các thao tác nghiệp vụ qua repository.
- **LogisticsDesktop.DAL**: kết nối SQL Server bằng ADO.NET `Microsoft.Data.SqlClient`; tất cả truy vấn đều dùng tham số.
- **LogisticsDesktop.DTO**: mô hình `Customer`, `Order`, `Driver`, `OrderStatusHistory`, `Payment` và trạng thái đơn hàng/thanh toán.
- **Database**: script tạo/cập nhật database, bảng, khóa và dữ liệu demo.

Project references: GUI → BLL/DTO, BLL → DAL/DTO, DAL → DTO.

## Báo cáo nghiệp vụ

Mục **Báo cáo hoạt động** tổng hợp hoạt động khách hàng, khối lượng công việc tài xế, trạng thái đơn hàng, lịch sử đổi trạng thái và phí vận chuyển chưa thu. Các báo cáo nhận khoảng ngày; báo cáo khách hàng, tài xế, lịch sử và phí chưa thu hỗ trợ thêm từ khóa. Người dùng có thể xem/in báo cáo bằng RDLC hoặc xuất kết quả thành CSV mã hóa UTF-8.

Mỗi báo cáo đi qua `IReportService` trong BLL và `IReportRepository` trong DAL. `ReportRepository` dùng ADO.NET với tham số cho bộ lọc ngày và từ khóa; DTO báo cáo chỉ mang dữ liệu từ DAL lên GUI. Khi in, GUI chuyển DTO thành `DataSet` theo schema `LogisticsDesktop.GUI/Reports/LogisticsReportDataSet.xsd`, nạp mẫu `LogisticsOperations.rdlc` vào `LocalReport` và gắn `ReportDataSource`. `ServiceFactory` tập trung khởi tạo các triển khai, còn Form nhận interface qua constructor. Cách này giữ kiến trúc ba lớp và SQL Server/ADO.NET theo yêu cầu đồ án. Lịch sử trạng thái được lưu theo UTC nên bộ lọc và thời điểm hiển thị được đổi theo múi giờ của máy.

Dự án vẫn target `net10.0-windows`. Package Microsoft ReportViewer trên NuGet chỉ hỗ trợ .NET Framework, nên GUI dùng `ReportViewerCore.WinForms` để chạy LocalReport trên .NET hiện tại. Đây là bản port do cộng đồng phát triển, không phải package được Microsoft hỗ trợ chính thức. ReportViewer được tạo trong code vì package port không hỗ trợ WinForms Designer cho chính control; Form vẫn có thể mở bằng Designer. Để sửa mẫu `.rdlc` trong Visual Studio, cài extension **Microsoft RDLC Report Designer**. Giữ schema XSD đồng bộ với các trường `Column1` đến `Column7` của mẫu báo cáo.

## Phân công nhóm

- **Nhóm trưởng**: BLL, DTO và tích hợp hệ thống.
- **Thành viên 2**: DAL và SQL Server.
- **Thành viên 3**: `FrmCustomer`.
- **Thành viên 4**: `FrmOrder`.
- **Thành viên 5**: `FrmMain`.

Không commit connection string chứa mật khẩu hoặc thông tin bí mật. Dùng biến môi trường `LOGISTICS_SQLSERVER_CONNECTION_STRING` khi cần cấu hình riêng.
