# Tuần 3 — Hoàn thiện quản lý tài xế và lịch sử đơn hàng

## 🎯 Mục tiêu tuần

Hoàn thiện luồng quản lý tài xế theo mô hình GUI – BLL – DAL – DTO; ghi nhận và xem lịch sử thay đổi trạng thái đơn hàng; tích hợp màn hình tài xế vào ứng dụng chính.

Các bảng `Drivers`, `Orders`, `OrderStatusHistory` và DTO liên quan đã có từ tuần 2. Tuần này tập trung sử dụng các thành phần đó, không tạo lại database.

## 🌿 Quy tắc Git chung

- Mỗi thành viên làm đúng branch được giao và tạo Pull Request về `main`.
- Không commit trực tiếp lên `main`.
- BLL không viết SQL; GUI không gọi DAL trực tiếp.
- DAL dùng ADO.NET và truy vấn có tham số.
- TV5 tích hợp sau khi các PR DAL, BLL và GUI đã được merge.

---

## TV1 — BLL quản lý tài xế

### 🎯 Mục tiêu

Xây dựng nghiệp vụ và kiểm tra dữ liệu cho chức năng quản lý tài xế.

### 📌 Công việc

- Tạo `DriverService` triển khai `IDriverService`.
- Thực hiện thêm, sửa, xóa, lấy danh sách và tìm kiếm tài xế qua `IDriverRepository`.
- Kiểm tra họ tên, số điện thoại, số bằng lái và mã tài xế khi sửa/xóa.
- Trả về lỗi đầu vào bằng tiếng Việt, không truy vấn SQL trong BLL.
- Không tự tạo thêm DTO hoặc bảng `Drivers` vì các thành phần này đã có.

### 📂 Phạm vi chỉnh sửa

- `LogisticsDesktop.BLL/Services/DriverService.cs`
- `LogisticsDesktop.BLL/Interfaces/IDriverService.cs` (chỉ cập nhật nếu cần thống nhất chữ ký)

### 🌿 Git Branch

`feature/week3-driver-bll`

### ⚠️ Phụ thuộc

`IDriverRepository` do TV2 cung cấp. Có thể phát triển song song theo chữ ký đã thống nhất; merge sau TV2.

### ✅ Hoàn thành khi

- `DriverService` triển khai đủ các phương thức trong `IDriverService`.
- Dữ liệu không hợp lệ bị chặn trước khi gọi repository.
- BLL không chứa câu lệnh SQL và build thành công sau khi merge DAL.

---

## TV2 — DAL quản lý tài xế

### 🎯 Mục tiêu

Kết nối bảng `Drivers` bằng ADO.NET và cung cấp các thao tác truy cập dữ liệu cho BLL.

### 📌 Công việc

- Tạo `IDriverRepository`.
- Tạo `DriverRepository` dùng `DbConnectionFactory`.
- Viết các hàm thêm, sửa, xóa, lấy danh sách và tìm kiếm tài xế.
- Dùng tham số SQL cho toàn bộ dữ liệu đầu vào.
- Ánh xạ đúng `DriverID`, `FullName`, `PhoneNumber`, `LicenseNumber`, `IsActive`.
- Xử lý số bằng lái trùng theo khóa/ràng buộc hiện có trong database.

### 📂 Phạm vi chỉnh sửa

- `LogisticsDesktop.DAL/Interfaces/IDriverRepository.cs`
- `LogisticsDesktop.DAL/Repositories/DriverRepository.cs`

### 🌿 Git Branch

`feature/week3-driver-dal`

### ✅ Hoàn thành khi

- CRUD và tìm kiếm làm việc với bảng `Drivers` hiện có.
- Không nối chuỗi trực tiếp giá trị người dùng vào SQL.
- Build thành công; không sửa lại script tạo bảng nếu không có lý do cần thiết.

---

## TV3 — Form quản lý tài xế

### 🎯 Mục tiêu

Tạo giao diện WinForms quản lý tài xế, dùng được bằng Windows Forms Designer.

### 📌 Công việc

- Tạo `FrmDriver` dưới dạng `partial class` kế thừa `Form`.
- Tạo file `.Designer.cs`, `.resx` và liên kết đúng trong `.csproj`.
- Tạo ô họ tên, số điện thoại, số bằng lái, trạng thái hoạt động và mã tài xế chỉ đọc.
- Tạo `DataGridView` cùng nút Thêm, Sửa, Xóa, Tìm kiếm, Làm mới.
- Gọi `IDriverService`; không viết SQL hoặc gọi DAL trong Form.
- Giữ constructor mặc định để mở Form bằng **View Designer**; không tải dữ liệu database ở chế độ Designer.

### 📂 Phạm vi chỉnh sửa

- `LogisticsDesktop.GUI/Forms/FrmDriver.cs`
- `LogisticsDesktop.GUI/Forms/FrmDriver.Designer.cs`
- `LogisticsDesktop.GUI/Forms/FrmDriver.resx`
- `LogisticsDesktop.GUI/LogisticsDesktop.GUI.csproj`

### 🌿 Git Branch

`feature/week3-driver-ui`

### ✅ Hoàn thành khi

- Form mở được bằng **View Designer**.
- Tên control rõ ràng, thao tác CRUD/tìm kiếm gọi qua `IDriverService`.
- Giao diện hiển thị tiếng Việt và không truy cập database khi mở Designer.

---

## TV4 — Lịch sử trạng thái đơn hàng

### 🎯 Mục tiêu

Ghi lại lịch sử trạng thái và cho phép xem các lần thay đổi của một đơn hàng.

### 📌 Công việc

- Mở rộng `IOrderRepository` và `OrderRepository` để lấy lịch sử theo mã đơn.
- Khi tạo đơn, ghi nhận trạng thái đầu tiên; khi trạng thái thay đổi, ghi trạng thái cũ, trạng thái mới, thời điểm và ghi chú.
- Cập nhật đơn và ghi lịch sử trong cùng transaction để dữ liệu không bị lệch.
- Mở rộng `IOrderService` để GUI lấy lịch sử qua BLL.
- Thêm nút xem lịch sử trên `FrmOrder` và một Form/dialog hiển thị thời gian, trạng thái cũ/mới, ghi chú.
- Khi xóa đơn, xóa lịch sử liên quan cùng transaction để không vi phạm khóa ngoại.

### 📂 Phạm vi chỉnh sửa

- `LogisticsDesktop.DAL/Interfaces/IOrderRepository.cs`
- `LogisticsDesktop.DAL/Repositories/OrderRepository.cs`
- `LogisticsDesktop.BLL/Interfaces/IOrderService.cs`
- `LogisticsDesktop.BLL/Services/OrderService.cs`
- `LogisticsDesktop.GUI/Forms/FrmOrder.cs`
- `LogisticsDesktop.GUI/Forms/FrmOrder.Designer.cs`
- `LogisticsDesktop.GUI/Forms/FrmOrderHistory.cs`
- `LogisticsDesktop.GUI/Forms/FrmOrderHistory.Designer.cs`
- `LogisticsDesktop.GUI/Forms/FrmOrderHistory.resx`
- `LogisticsDesktop.GUI/LogisticsDesktop.GUI.csproj`

### 🌿 Git Branch

`feature/week3-order-status-history`

### ✅ Hoàn thành khi

- Tạo đơn ghi được trạng thái ban đầu.
- Chỉ khi trạng thái đổi mới thêm một dòng lịch sử.
- Lịch sử xem được từ đơn đã chọn; cập nhật/xóa dữ liệu dùng transaction và tham số SQL.

---

## TV5 — Tích hợp quản lý tài xế vào FrmMain

### 🎯 Mục tiêu

Nối `DriverService` vào ứng dụng và bật điều hướng tới `FrmDriver`.

### 📌 Công việc

- Đăng ký `DriverRepository` và `DriverService` trong `ServiceFactory`.
- Cập nhật `Program.cs` và constructor `FrmMain` để truyền `IDriverService`.
- Bật nút **Quản lý tài xế** và mở `FrmDriver` khi người dùng nhấn.
- Giữ điều hướng khách hàng, đơn hàng và nút thoát đang hoạt động.
- Kiểm tra luồng khởi chạy, mở ba Form và xử lý lỗi kết nối dễ hiểu.

### 📂 Phạm vi chỉnh sửa

- `LogisticsDesktop.BLL/Services/ServiceFactory.cs`
- `LogisticsDesktop.GUI/Program.cs`
- `LogisticsDesktop.GUI/Forms/FrmMain.cs`
- `LogisticsDesktop.GUI/Forms/FrmMain.Designer.cs`

### 🌿 Git Branch

`feature/week3-main-integration`

### ⚠️ Phụ thuộc

Tích hợp sau khi TV1, TV2 và TV3 đã merge vào `main`.

### ✅ Hoàn thành khi

- Chạy ứng dụng mở được `FrmMain`.
- Các mục Khách hàng, Đơn hàng, Tài xế đều mở đúng Form.
- Tài xế có thể thêm, sửa, xóa và tìm kiếm thông qua BLL/DAL.

---

## Thứ tự Pull Request gợi ý

1. TV2 — Driver DAL.
2. TV1 — Driver BLL và TV3 — FrmDriver.
3. TV4 — Lịch sử trạng thái đơn hàng.
4. TV5 — Tích hợp điều hướng sau khi các thành phần phụ thuộc đã có trên `main`.
