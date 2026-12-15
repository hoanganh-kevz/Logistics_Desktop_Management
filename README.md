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

- **C# / .NET 10, Windows Forms:** giao diện được tổ chức bằng các Form có `.cs`, `.Designer.cs` và `.resx`.
- **SQL Server, ADO.NET:** truy vấn có tham số bằng `Microsoft.Data.SqlClient`; các thao tác liên quan nhiều bảng dùng transaction.
- **RDLC và ReportViewerCore.WinForms:** xem và in báo cáo.
- **GUI – BLL – DAL – DTO:** GUI xử lý tương tác; BLL kiểm tra quy tắc nghiệp vụ; DAL truy cập SQL Server; DTO truyền dữ liệu giữa các lớp.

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

## Thành viên và phần việc chính

Phân công dưới đây mô tả nhiệm vụ chính của từng người trong các tuần đầu. Những phần tích hợp và mở rộng sau đó được rà soát trên mã nguồn chung.

| Thành viên | Phần việc chính |
| --- | --- |
| **Nguyễn Hoàng Anh** – nhóm trưởng | Thiết kế DTO, interface và BLL; kiểm tra dữ liệu, tích hợp các lớp, lịch sử đơn hàng, báo cáo và hoàn thiện hệ thống. |
| **Phạm Minh Trung** | Thiết kế SQL Server, script tạo bảng và dữ liệu mẫu; `DbConnectionFactory`, DAL và repository tài xế. |
| **Bảo Hân** | Thiết kế giao diện quản lý khách hàng (`FrmCustomer`) và tài xế (`FrmDriver`) bằng WinForms Designer. |
| **Minh Phương** | Thiết kế giao diện quản lý đơn hàng (`FrmOrder`) và các control nhập, tìm kiếm, hiển thị đơn hàng. |
| **Kim Ngân** | Thiết kế màn hình chính (`FrmMain`), menu điều hướng và tích hợp màn hình tài xế vào ứng dụng. |

Chi tiết từng commit và phần việc có thể xem tại [lịch sử Git](https://github.com/hoanganh-kevz/Logistics_Desktop_Management/commits/main) và các issue/pull request của repository.

## Chạy thử

Yêu cầu: **Windows**, **.NET 10 SDK**, **Visual Studio hỗ trợ .NET 10/WinForms Designer**, và **SQL Server hoặc SQL Server LocalDB**.

1. Clone repository và mở `LogisticsDesktop.slnx`.
2. Chạy `Database/CreateDatabase.sql` trên SQL Server để tạo `LogisticsDesktopDB`.
3. Chạy các script dữ liệu mẫu theo thứ tự trong [Phụ lục A – Hướng dẫn cài đặt và chạy thử](docs/PhuLuc-A-HuongDan-Chay-Thu.md).
4. Đặt `LogisticsDesktop.GUI` làm startup project, build và chạy. Lần đầu ứng dụng sẽ yêu cầu tạo tài khoản quản trị viên nếu database chưa có tài khoản.

Mặc định ứng dụng kết nối `(localdb)\MSSQLLocalDB` bằng Windows Authentication. Nếu dùng SQL Server khác, đặt biến môi trường `LOGISTICS_SQLSERVER_CONNECTION_STRING` theo hướng dẫn trong phụ lục. Không lưu mật khẩu hoặc chuỗi kết nối riêng của máy vào Git.

## Phụ lục và tài liệu tham khảo trong báo cáo

- [Phụ lục A – Cài đặt, dữ liệu mẫu và kịch bản chạy thử](docs/PhuLuc-A-HuongDan-Chay-Thu.md)
- [Script cơ sở dữ liệu](Database/CreateDatabase.sql) và [thư mục migration](Database/Migrations)
- [Mẫu báo cáo RDLC](LogisticsDesktop.GUI/Reports/LogisticsOperations.rdlc) và [DataSet](LogisticsDesktop.GUI/Reports/LogisticsReportDataSet.xsd)

Có thể đặt các đường dẫn này trong phần phụ lục của báo cáo Word hoặc thêm link tới README của repository. Repository đang ở chế độ **Private**, nên người xem cần được cấp quyền GitHub để mở link.
