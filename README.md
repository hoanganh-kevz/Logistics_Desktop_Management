# Logistics Desktop

Đồ án lập trình Desktop xây dựng ứng dụng quản lý và điều phối hoạt động vận chuyển. Ứng dụng chạy trên Windows, dùng Windows Forms để nhập và tra cứu dữ liệu, SQL Server để lưu trữ, và ADO.NET để truy cập cơ sở dữ liệu.

## Chức năng

| Nhóm | Nội dung |
| --- | --- |
| Tài khoản | Đăng nhập, đổi mật khẩu, quản lý tài khoản và phân quyền theo vai trò. |
| Khách hàng và đơn hàng | Quản lý khách hàng, đơn hàng, kiện hàng, tính phí vận chuyển và lưu lịch sử trạng thái. |
| Tài xế và đội xe | Quản lý hồ sơ tài xế, phương tiện, phân công tài xế và lịch bảo trì. |
| Kho | Quản lý kho, mặt hàng, tồn kho và phiếu nhập/xuất. |
| Điều phối | Lập tuyến từ các đơn hàng, kiểm tra tải trọng và cập nhật kết quả giao hàng. |
| Báo cáo | Xem, in báo cáo hoạt động và bảng lương tài xế; xuất dữ liệu CSV. |

Các màn hình quản lý dữ liệu có tìm kiếm, kiểm tra đầu vào và thông báo lỗi. Phần điều phối, kho và đội xe là nội dung mở rộng của đồ án.

## Công nghệ và kiến trúc

- **C# / .NET Framework 4.8, Windows Forms:** giao diện được tổ chức bằng các Form có `.cs`, `.Designer.cs` và `.resx`.
- **SQL Server, ADO.NET:** truy vấn có tham số bằng `System.Data.SqlClient`; các thao tác liên quan nhiều bảng dùng transaction.
- **RDLC và Microsoft ReportViewer:** xem và in báo cáo bằng package `Microsoft.ReportingServices.ReportViewerControl.Winforms`.
- **GUI - BLL - DAL - DTO:** GUI xử lý tương tác; BLL kiểm tra quy tắc nghiệp vụ; DAL truy cập SQL Server; DTO truyền dữ liệu giữa các lớp.

```mermaid
flowchart LR
    GUI[GUI · WinForms] --> BLL[BLL · Nghiệp vụ]
    BLL --> DAL[DAL · ADO.NET]
    DAL --> DB[(SQL Server)]
    GUI -. DTO .-> DTO[DTO dùng chung]
    BLL -. DTO .-> DTO
    DAL -. DTO .-> DTO
```

| Thư mục | Vai trò |
| --- | --- |
| `LogisticsDesktop.GUI/Forms` | Form và các file Designer, chia theo nghiệp vụ. |
| `LogisticsDesktop.BLL/Interfaces`, `Services` | Hợp đồng service, kiểm tra dữ liệu và xử lý nghiệp vụ. |
| `LogisticsDesktop.DAL/Database`, `Interfaces`, `Repositories` | Kết nối SQL Server và các repository ADO.NET. |
| `LogisticsDesktop.DTO/Models`, `Interfaces`, `Reports` | Mô hình dữ liệu và các dòng dữ liệu báo cáo. |
| `Database` | Script tạo schema, migration và dữ liệu mẫu. |

## Phân công nhóm

Mỗi thành viên phụ trách một mảng chính và một báo cáo RDLC riêng. Khi tích hợp, cả nhóm cùng kiểm tra luồng GUI → BLL → DAL và dữ liệu hiển thị.

| Thành viên | Mảng phụ trách | Báo cáo RDLC được giao |
| --- | --- | --- |
| **Nguyễn Hoàng Anh** - nhóm trưởng | BLL, DTO: mô hình dữ liệu, interface service, kiểm tra đầu vào, quy tắc nghiệp vụ và tích hợp. | Đơn hàng theo trạng thái - `OrderStatusReport.rdlc` |
| **Phạm Minh Trung** | SQL Server, DAL: thiết kế bảng, dữ liệu mẫu, kết nối ADO.NET, repository và truy vấn báo cáo. | Khối lượng công việc theo tài xế - `DriverWorkloadReport.rdlc` |
| **Bảo Hân** | GUI: màn hình khách hàng và tài xế; nhập liệu, hiển thị và thao tác trên Form. | Đơn hàng theo khách hàng - `CustomerActivityReport.rdlc` |
| **Minh Phương** | GUI: màn hình đơn hàng, kiện hàng và lịch sử trạng thái. | Lịch sử thay đổi trạng thái đơn - `OrderHistoryReport.rdlc` |
| **Kim Ngân** | GUI: màn hình chính, điều hướng, màn hình báo cáo và bảng lương. | Bảng lương tài xế - `DriverPayrollReport.rdlc` |

**Báo cáo RDLC:** ứng dụng hiện có năm mẫu riêng, được nhúng vào project và mở từ các màn hình tương ứng: [`OrderStatusReport.rdlc`](LogisticsDesktop.GUI/Reports/OrderStatusReport.rdlc), [`DriverWorkloadReport.rdlc`](LogisticsDesktop.GUI/Reports/DriverWorkloadReport.rdlc), [`CustomerActivityReport.rdlc`](LogisticsDesktop.GUI/Reports/CustomerActivityReport.rdlc), [`OrderHistoryReport.rdlc`](LogisticsDesktop.GUI/Reports/OrderHistoryReport.rdlc) và [`DriverPayrollReport.rdlc`](LogisticsDesktop.GUI/Reports/DriverPayrollReport.rdlc). Bốn báo cáo vận hành nằm trong màn hình Báo cáo hoạt động; bảng lương có nút Xem/in RDLC riêng.

Chi tiết từng commit và phần việc có thể xem tại [lịch sử Git](https://github.com/hoanganh-kevz/Logistics_Desktop_Management/commits/main) và các issue/pull request của repository.

## Chạy thử

Yêu cầu: **Windows**, **Visual Studio 2022 17.8 trở lên** với workload .NET desktop, **.NET Framework 4.8 Developer Pack** và **SQL Server hoặc SQL Server LocalDB**. Cả bốn project ứng dụng đều target `net48`. SDK 8 trong `global.json` chỉ cung cấp compiler/build tools; nó không phải runtime target của ứng dụng.

1. Clone repository và mở `LogisticsDesktop.sln` trong Visual Studio.
2. Chạy [`Database/CreateDatabase.sql`](Database/CreateDatabase.sql) trên SQL Server để tạo `LogisticsDesktopDB` (16 bảng).
3. Chạy các script dữ liệu mẫu theo thứ tự:
   - [`Database/SeedData.sql`](Database/SeedData.sql) *(bắt buộc trước các bước sau: 3 khách hàng, 2 tài xế, 3 đơn hàng mẫu)*
   - [`Database/SeedDemoScale.sql`](Database/SeedDemoScale.sql) *(tùy chọn: mở rộng lên ~50 khách hàng, 50 tài xế, 100 đơn hàng)*
   - [`Database/SeedInventory.sql`](Database/SeedInventory.sql) *(2 kho, 8 mã hàng, tồn kho và phiếu nhập/xuất)*
   - [`Database/SeedFleet.sql`](Database/SeedFleet.sql) *(10 phương tiện, phân công tài xế và lịch bảo trì)*
   - [`Database/SeedDispatch.sql`](Database/SeedDispatch.sql) *(tuyến giao hàng mẫu `DEMO-ROUTE-001`; chạy sau `SeedData.sql` và `SeedFleet.sql`)*
4. Đặt `LogisticsDesktop.GUI` làm startup project, build và chạy.
   - Các script SQL không chèn sẵn tài khoản vào `dbo.UserAccounts`. Ở lần chạy đầu tiên khi bảng tài khoản còn trống, màn hình đăng nhập sẽ tự chuyển sang chế độ **Thiết lập tài khoản quản trị đầu tiên** (`Tạo quản trị viên`).
   - Quy tắc hợp lệ khi tạo tài khoản: tên đăng nhập **4–50 ký tự** (`chữ`, `số`, `.`, `_`, `-`), mật khẩu **10–128 ký tự** có ít nhất **1 chữ cái và 1 chữ số**.
   - Sau khi đăng nhập bằng tài khoản Quản trị viên vừa tạo, có thể vào mục **Quản lý tài khoản** để tạo thêm các vai trò `Điều phối viên`, `Tài xế` (gắn hồ sơ tài xế) hoặc `Nhân viên kho`.

Mặc định ứng dụng kết nối `(localdb)\MSSQLLocalDB` bằng Windows Authentication. Nếu dùng SQL Server khác (ví dụ `Server=.`), đặt biến môi trường `LOGISTICS_SQLSERVER_CONNECTION_STRING` (ví dụ: `Server=.;Database=LogisticsDesktopDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;`). Không lưu mật khẩu hoặc chuỗi kết nối riêng của máy vào Git.

## Tài liệu và tài nguyên trong repository

- [Script tạo cơ sở dữ liệu](Database/CreateDatabase.sql) và [thư mục migration](Database/Migrations)
- [Bộ script dữ liệu mẫu](Database) (`SeedData.sql`, `SeedDemoScale.sql`, `SeedInventory.sql`, `SeedFleet.sql`, `SeedDispatch.sql`)
- [Năm mẫu báo cáo RDLC](LogisticsDesktop.GUI/Reports) và [DataSet](LogisticsDesktop.GUI/Reports/LogisticsReportDataSet.xsd)

Repository đang ở chế độ **Private**, nên người xem cần được cấp quyền GitHub để mở link.
