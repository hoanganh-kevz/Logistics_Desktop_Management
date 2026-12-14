# Logistics Desktop

Ứng dụng Windows Forms quản lý khách hàng và đơn hàng vận chuyển, viết bằng C#/.NET 10 LTS theo kiến trúc GUI – BLL – DAL – DTO.

## Phân chia các lớp

```mermaid
flowchart LR
    GUI[GUI · WinForms] --> BLL[BLL · Nghiệp vụ]
    BLL --> DAL[DAL · ADO.NET]
    DAL --> DB[(SQL Server)]
    GUI -. DTO .-> DTO[DTO dùng chung]
    BLL -. DTO .-> DTO
    DAL -. DTO .-> DTO
```

- `LogisticsDesktop.GUI`: Form thu thập/hiển thị dữ liệu và gọi service của BLL. `Forms/` được chia theo nghiệp vụ; mỗi Form giữ `.cs`, `.Designer.cs` và `.resx` trong cùng thư mục.
- `LogisticsDesktop.BLL`: service, interface service, kiểm tra dữ liệu và quy tắc nghiệp vụ. Các service được chia theo nghiệp vụ; `Services/ServiceFactory.cs` tạo repository và service lúc khởi động.
- `LogisticsDesktop.DAL`: `DbConnectionFactory`, interface/repository ADO.NET và toàn bộ truy vấn tham số hóa. Các repository được xếp trong `Repositories/` theo nghiệp vụ (`Customers`, `Orders`, `Dispatch`, `Fleet`, `Inventory`...).
- `LogisticsDesktop.DTO`: mô hình nghiệp vụ trong `Models/` theo từng nhóm, interface dùng chung trong `Interfaces/`, dữ liệu trình bày báo cáo trong `Reports/`.

## Liên hệ với slide môn học

- Chương 1: Form, control, thuộc tính và sự kiện được thiết kế bằng WinForms Designer.
- Chương 2: DAL dùng `SqlConnection`, `SqlCommand`, `SqlDataReader` và tham số ADO.NET để làm việc với SQL Server. Dự án dùng `Microsoft.Data.SqlClient`, phiên bản hiện hành của thư viện SQL Client trong ví dụ slide.
- Chương 3: GUI gọi BLL, BLL gọi DAL, còn DTO mang dữ liệu giữa các lớp. Các Form không chứa câu lệnh SQL.
- Chương 7: Báo cáo dùng RDLC, DataSet và ReportViewer. Package trong slide dành cho .NET Framework; dự án .NET 10 dùng `ReportViewerCore.WinForms` để hiển thị cùng mẫu RDLC.

MoMo, điều phối tuyến, kho và đội xe là phần mở rộng của đồ án; luồng CRUD khách hàng, tài xế, đơn hàng và báo cáo vẫn có thể được trình bày độc lập theo nội dung môn học.

Danh sách khách hàng và đơn hàng được tìm kiếm, đếm và phân trang ngay trong SQL Server (50 bản ghi mỗi trang); Form không tải toàn bộ lịch sử vào bộ nhớ chỉ để hiển thị một trang.

Lỗi dữ liệu đầu vào được báo từ BLL; lỗi truy xuất được DAL ném lên; GUI hiển thị thông báo phù hợp cho người dùng.

## Yêu cầu môi trường

- .NET 10 SDK.
- Visual Studio 2026 (18.0+) để được hỗ trợ chính thức khi build target `net10.0` và dùng Windows Forms Designer.
- SQL Server hoặc SQL Server LocalDB.

## Chạy ứng dụng

1. Mở `Database/CreateDatabase.sql` trong SQL Server Management Studio và chạy để tạo/cập nhật `LogisticsDesktopDB` cùng các bảng nghiệp vụ hiện tại.
2. Chạy `Database/SeedData.sql` để thêm dữ liệu cơ bản. Script có thể chạy lại mà không nhân đôi bản ghi demo.
3. Chạy `Database/SeedDemoScale.sql` để có dữ liệu thực hành: khoảng 50 khách hàng, 50 tài xế và 100 đơn hàng. Script không tạo thanh toán MoMo giả.
4. Chạy `Database/SeedInventory.sql` để tạo kho, vật tư và tồn đầu kỳ. Chạy `Database/SeedFleet.sql` sau `SeedDemoScale.sql` để tạo 10 xe demo, tối đa 8 phân công tài xế và lịch bảo trì mẫu.
5. Chạy `Database/SeedDispatch.sql` sau `SeedFleet.sql` nếu muốn có sẵn một tuyến demo. Script chọn đơn chưa nằm trong tuyến mở, chọn xe/tài xế sẵn sàng, kiểm tra sức chứa và không tạo trùng tuyến khi chạy lại.
6. Bảng lương tài xế được lưu trong cùng database. Lương tháng = lương cơ bản + phụ cấp nhiên liệu + số đơn giao thành công trong tháng × thưởng mỗi đơn. Mở từ menu **Bảng lương tài xế** bằng tài khoản quản trị viên.
7. Mặc định, ứng dụng dùng Windows Authentication với `(localdb)\MSSQLLocalDB`. Nếu dùng instance khác, đặt biến môi trường `LOGISTICS_SQLSERVER_CONNECTION_STRING`, ví dụ:

   ```text
   Server=localhost\SQLEXPRESS;Database=LogisticsDesktopDB;Integrated Security=True;TrustServerCertificate=True;
   ```

   Nếu LocalDB báo lỗi khởi tạo nhưng máy có SQL Server mặc định, chạy `Database/CreateDatabase.sql` và các script seed trên instance `.`. Sau đó đặt connection string cho tài khoản Windows đang chạy Visual Studio:

   ```powershell
   [Environment]::SetEnvironmentVariable('LOGISTICS_SQLSERVER_CONNECTION_STRING', 'Server=.;Database=LogisticsDesktopDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;', 'User')
   ```

   Đóng rồi mở lại Visual Studio để ứng dụng nhận biến môi trường mới. `Encrypt=False` chỉ dùng cho SQL Server cục bộ khi cấu hình TLS của máy chưa sẵn sàng; với máy chủ từ xa, cấu hình chứng chỉ TLS hợp lệ.

8. Mở `LogisticsDesktop.slnx` bằng Visual Studio 2026 (18.0+), chọn `LogisticsDesktop.GUI` làm startup project và chạy ứng dụng. Có thể mở từng Form bằng **View Designer** trong Solution Explorer.

### Cập nhật database đã có dữ liệu

`Database/CreateDatabase.sql` là script khởi tạo/cập nhật đầy đủ cho phiên bản hiện tại. Với database cũ cần giữ dữ liệu, chạy những migration còn thiếu trong `Database/Migrations` theo thứ tự phụ thuộc: `20261214_AddPackagesAndOrderDetails.sql`, `20261214_AddUserAccounts.sql`, `20261214_AddInventory.sql`, `20261214_AddFleetManagement.sql`, `20261214_AddDispatchRoutes.sql`, rồi `20261214_AddDriverPayroll.sql`. Các script migration nhắm tới database duy nhất `LogisticsDesktopDB`; kiểm tra database đích trước khi chạy. Chỉ chạy lại các script seed khi cần thêm hoặc cập nhật dữ liệu demo.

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

- **LogisticsDesktop.GUI**: các Windows Form cho khách hàng, đơn hàng, tài xế, kho, đội xe, điều phối, báo cáo và thanh toán; Form gọi BLL, không chứa câu lệnh SQL.
- **LogisticsDesktop.BLL**: kiểm tra dữ liệu, phân quyền và điều phối các thao tác nghiệp vụ qua repository.
- **LogisticsDesktop.DAL**: kết nối SQL Server bằng ADO.NET `Microsoft.Data.SqlClient`; truy vấn dùng tham số và các thao tác nhiều bảng được gói trong transaction.
- **LogisticsDesktop.DTO**: mô hình logistics, thanh toán, kho, phương tiện, phân công, tuyến giao và các lớp OOP `Person`/`Staff` cùng các lớp nhân sự chuyên biệt.
- **Database**: script tạo/cập nhật database, bảng, khóa và dữ liệu demo.

Project references: GUI → BLL/DTO, BLL → DAL/DTO, DAL → DTO.

## Kho, đội xe và điều phối

- **Quản lý kho** ghi nhận vật tư, tồn kho theo kho và lịch sử nhập/xuất. Số dư được cập nhật cùng giao dịch với phiếu kho.
- **Đội xe** quản lý phương tiện, lịch sử phân công tài xế và bảo trì. Không thể thu hồi phân công khi xe/tài xế còn tuyến đã lên kế hoạch hoặc đang chạy.
- **Điều phối và theo dõi** cho phép lập tuyến từ các đơn đủ điều kiện, chọn một phân công xe/tài xế đang hiệu lực và sắp thứ tự điểm giao. Trọng lượng kiện được cộng để kiểm tra tải trọng xe trước khi lưu tuyến. Khi bắt đầu tuyến, đơn được chuyển sang `InTransit`; kết quả giao thành công cập nhật đơn, kiện và lịch sử trạng thái trong cùng transaction.
- Trạng thái kiện hiển thị bằng tiếng Việt; khi xe khởi hành, kiện chuyển sang đang giao. Giao thất bại được lưu trên kiện và tuyến để có thể điều phối lại.
- Tài khoản tài xế chỉ xem tuyến gắn với hồ sơ của mình và cập nhật tiến độ tuyến đó. Quản trị viên/điều phối viên lập và quản lý tuyến.
- Không xóa đơn đã có lịch sử tuyến để giữ quan hệ khóa ngoại và dữ liệu đối chiếu. Không đổi trạng thái hoặc tài xế của đơn khi điểm giao còn mở; hãy hoàn tất hoặc hủy tuyến trước.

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
