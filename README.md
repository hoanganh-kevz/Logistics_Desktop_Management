# Logistics Desktop

Khung đồ án cuối kỳ môn **Lập trình Desktop - Hệ thống quản lý Logistics**, dùng C#/.NET 10 LTS Windows Forms theo kiến trúc GUI - BLL - DAL - DTO.

## Yêu cầu môi trường

- .NET 10 SDK.
- Visual Studio 2026 (18.0+) để được hỗ trợ chính thức khi build target `net10.0` và dùng Windows Forms Designer.
- .NET 10 là bản LTS ổn định; Microsoft dự kiến hỗ trợ đến **14/11/2028**. Xem [chính sách hỗ trợ .NET](https://dotnet.microsoft.com/en-us/platform/support/policy).

## Mở Solution

Mở `LogisticsDesktop.slnx` bằng Visual Studio 2026 (18.0+) có hỗ trợ `.slnx`. Chọn `LogisticsDesktop.GUI` làm startup project để chạy ứng dụng. Có thể mở các Form trong `LogisticsDesktop.GUI/Forms` bằng **View Designer** trong Solution Explorer.

GUI target `net10.0-windows`; BLL, DAL và DTO target `net10.0`.

## Trách nhiệm các Project

- **LogisticsDesktop.GUI**: ứng dụng Windows Forms, các Form giao diện và helper phía giao diện.
- **LogisticsDesktop.BLL**: interface và dịch vụ xử lý nghiệp vụ; hiện chỉ có khung class/interface.
- **LogisticsDesktop.DAL**: repository và thành phần truy cập dữ liệu; hiện chưa kết nối SQL Server.
- **LogisticsDesktop.DTO**: các đối tượng truyền dữ liệu `Customer` và `Order`.
- **Database**: vị trí dành cho script khởi tạo cơ sở dữ liệu và dữ liệu mẫu.

## Phân công nhóm

- **Nhóm trưởng**: quản lý Solution, BLL và tích hợp hệ thống.
- **Thành viên 2**: DAL và SQL Server.
- **Thành viên 3**: `FrmCustomer`.
- **Thành viên 4**: `FrmOrder`.
- **Thành viên 5**: `FrmMain`.

## Quy ước làm việc

- Tạo nhánh và commit theo quy ước nhóm thống nhất; không sửa trực tiếp file của thành viên khác khi đang làm song song.
- Giữ đúng chiều tham chiếu project: GUI → BLL/DTO, BLL → DAL/DTO, DAL → DTO.
- Form được chỉnh bằng Windows Forms Designer; để phần sinh tự động trong các file `.Designer.cs`.
- Không thêm connection string, mật khẩu hoặc thông tin bí mật vào Git.

Các project hiện là bộ khung ban đầu: chưa có CRUD, nghiệp vụ, kết nối cơ sở dữ liệu hay dữ liệu mẫu.
